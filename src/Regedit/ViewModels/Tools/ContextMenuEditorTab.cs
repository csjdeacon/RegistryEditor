// ------------------------------------------------------------
// Copyright (c) Jiri Polasek. All rights reserved.
// ------------------------------------------------------------

using System.Collections.ObjectModel;
using System.Security;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JPSoftworks.Regedit.Core.Registry;
using JPSoftworks.Regedit.ViewModels.Shell;
using Microsoft.Win32;

namespace JPSoftworks.Regedit.ViewModels.Tools;

internal enum ContextMenuScope
{
    CurrentUser,
    LocalMachine
}

internal sealed record ContextMenuLocation(string Id, string Name, string RelativePath);

internal sealed partial class ContextMenuEntry : ObservableObject
{
    public ContextMenuLocation Location { get; init; } = null!;
    public ContextMenuScope Scope { get; init; }
    public string Verb { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Command { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public bool Extended { get; init; }

    public string ScopeLabel => this.Scope == ContextMenuScope.CurrentUser ? "HKCU (usuario actual)" : "HKLM (todos los usuarios)";
    public string ScopeShort => this.Scope == ContextMenuScope.CurrentUser ? "HKCU" : "HKLM";
    public string ExtendedLabel => this.Extended ? "Sí" : "No";
    public string LocationName => this.Location.Name;

    public string RegistryPath => $@"Software\Classes\{this.Location.RelativePath}\{this.Verb}";
    public string FullKeyPath => $@"{(this.Scope == ContextMenuScope.CurrentUser ? "HKCU" : "HKLM")}\{this.RegistryPath}";

    public RegistryLocation ToRegistryLocation()
    {
        var hive = this.Scope == ContextMenuScope.CurrentUser ? RegistryHive.CurrentUser : RegistryHive.LocalMachine;
        return new RegistryLocation(hive, this.RegistryPath, null, RegistryView.Registry64);
    }
}

internal sealed record ContextMenuLocationFilter(string Id, string Name)
{
    public static readonly ContextMenuLocationFilter All = new("All", "Todas las ubicaciones");
}

internal sealed record ContextMenuScopeFilter(string Id, string Name)
{
    public static readonly ContextMenuScopeFilter Both = new("Both", "HKCU y HKLM");
    public static readonly ContextMenuScopeFilter User = new("HKCU", "Solo usuario actual (HKCU)");
    public static readonly ContextMenuScopeFilter Machine = new("HKLM", "Solo equipo (HKLM)");
}

internal sealed partial class ContextMenuEditorTab : WindowTab
{
    internal static readonly ContextMenuLocation[] Locations =
    [
        new("Files", "Archivos (todos los tipos)", @"*\shell"),
        new("AllFilesystemObjects", "Todos los objetos del sistema de archivos", @"AllFilesystemObjects\shell"),
        new("Directory", "Carpetas", @"Directory\shell"),
        new("DirectoryBackground", "Fondo de carpeta / escritorio", @"Directory\Background\shell"),
        new("DesktopBackground", "Fondo del escritorio", @"DesktopBackground\Shell"),
        new("Drive", "Unidades de disco", @"Drive\shell"),
        new("MyComputer", "Este equipo (Mi PC)", @"CLSID\{20D04FE0-3AEA-1069-A2D8-08002B30309D}\shell")
    ];

    internal static readonly ContextMenuLocationFilter[] LocationFiltersAll =
        [ContextMenuLocationFilter.All, .. Locations.Select(l => new ContextMenuLocationFilter(l.Id, l.Name))];

    internal static readonly ContextMenuScopeFilter[] ScopeFiltersAll =
        [ContextMenuScopeFilter.Both, ContextMenuScopeFilter.User, ContextMenuScopeFilter.Machine];

    public IReadOnlyList<ContextMenuLocationFilter> LocationFilters => LocationFiltersAll;
    public IReadOnlyList<ContextMenuScopeFilter> ScopeFilters => ScopeFiltersAll;

        public ContextMenuEditorTab() : base("Editor de menús contextuales", "\uE8A7")
    {
        this.SelectedLocationFilter = ContextMenuLocationFilter.All;
        this.SelectedScopeFilter = ContextMenuScopeFilter.Both;
        // Refresh is triggered by the second setter guard once both are set.
    }

    public override string Tooltip => "Editar entradas del menÃº contextual clÃ¡sico de Windows";

    [ObservableProperty]
    public partial ObservableCollection<ContextMenuEntry> Entries { get; private set; } = [];

    [ObservableProperty]
    public partial ContextMenuEntry? SelectedEntry { get; set; }

    [ObservableProperty]
    public partial ContextMenuLocationFilter SelectedLocationFilter { get; set; }

    [ObservableProperty]
    public partial ContextMenuScopeFilter SelectedScopeFilter { get; set; }

    [ObservableProperty]
    public partial string Status { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Warning { get; private set; } = "Las entradas clásicas aparecen en Windows 11 dentro de \"Mostrar más opciones\". Escribir en HKLM afecta a todos los usuarios y requiere una ventana de administrador.";

    public bool IsAdministrator { get; init; }

    partial void OnSelectedLocationFilterChanged(ContextMenuLocationFilter value) { if (value is not null && this.SelectedScopeFilter is not null) this.Refresh(); }
    partial void OnSelectedScopeFilterChanged(ContextMenuScopeFilter value) { if (value is not null && this.SelectedLocationFilter is not null) this.Refresh(); }

    public IEnumerable<ContextMenuLocation> SelectedLocations =>
        this.SelectedLocationFilter is null || this.SelectedLocationFilter.Id == ContextMenuLocationFilter.All.Id
            ? Locations
            : Locations.Where(l => l.Id == this.SelectedLocationFilter.Id);

    public ContextMenuScope[] SelectedScopes => (this.SelectedScopeFilter?.Id) switch
    {
        "HKCU" => new[] { ContextMenuScope.CurrentUser },
        "HKLM" => new[] { ContextMenuScope.LocalMachine },
        _ => new[] { ContextMenuScope.CurrentUser, ContextMenuScope.LocalMachine }
    };

    [RelayCommand]
    public void Refresh()
    {
        var selectedPath = this.SelectedEntry?.FullKeyPath;
        var items = new List<ContextMenuEntry>();
        foreach (var scope in this.SelectedScopes)
        {
            foreach (var location in this.SelectedLocations)
            {
                items.AddRange(ReadEntries(scope, location));
            }
        }

        this.Entries = new ObservableCollection<ContextMenuEntry>(items.OrderBy(e => e.LocationName).ThenBy(e => e.DisplayName, StringComparer.CurrentCultureIgnoreCase).ThenBy(e => e.Verb, StringComparer.CurrentCultureIgnoreCase));
        this.SelectedEntry = this.Entries.FirstOrDefault(e => string.Equals(e.FullKeyPath, selectedPath, StringComparison.OrdinalIgnoreCase))
                             ?? this.Entries.FirstOrDefault();
        this.Status = this.Entries.Count == 0
            ? "No se encontraron entradas personalizadas en las ubicaciones seleccionadas."
            : $"{this.Entries.Count} entrada(s) encontrada(s).";
    }

    public static IReadOnlyList<ContextMenuEntry> ReadEntries(ContextMenuScope scope, ContextMenuLocation location)
    {
        var result = new List<ContextMenuEntry>();
        try
        {
            using var root = OpenRoot(scope, writable: false);
            using var shell = root.OpenSubKey($@"Software\Classes\{location.RelativePath}");
            if (shell is null)
            {
                return result;
            }

            foreach (var verb in shell.GetSubKeyNames())
            {
                try
                {
                    using var verbKey = shell.OpenSubKey(verb);
                    if (verbKey is null)
                    {
                        continue;
                    }

                    var displayName = verbKey.GetValue("MUIVerb") as string;
                    if (string.IsNullOrWhiteSpace(displayName))
                    {
                        displayName = verbKey.GetValue(null) as string;
                    }
                    if (string.IsNullOrWhiteSpace(displayName))
                    {
                        displayName = verb;
                    }

                    string command = string.Empty;
                    using (var commandKey = verbKey.OpenSubKey("command"))
                    {
                        command = commandKey?.GetValue(null) as string ?? string.Empty;
                    }

                    result.Add(new ContextMenuEntry
                    {
                        Location = location,
                        Scope = scope,
                        Verb = verb,
                        DisplayName = displayName,
                        Command = command,
                        Icon = verbKey.GetValue("Icon") as string ?? string.Empty,
                        Position = verbKey.GetValue("Position") as string ?? string.Empty,
                        Extended = verbKey.GetValueNames().Contains("Extended", StringComparer.OrdinalIgnoreCase)
                    });
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
                {
                    // Skip entries that cannot be read.
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            // Skip locations that cannot be read.
        }

        return result;
    }

    public static void SaveEntry(ContextMenuEntry original, ContextMenuEntry updated)
    {
        if (updated.Scope == ContextMenuScope.LocalMachine && !IsAdministratorProcess())
        {
            throw new UnauthorizedAccessException("Para modificar HKLM (todos los usuarios) abre el Editor del Registro como administrador.");
        }

        using var root = OpenRoot(updated.Scope, writable: true);
        var shellPath = $@"Software\Classes\{updated.Location.RelativePath}";
        using var shell = root.CreateSubKey(shellPath, true) ?? throw new InvalidOperationException("No se pudo abrir la clave de shell.");

        var sameIdentity = string.Equals(original.FullKeyPath, updated.FullKeyPath, StringComparison.OrdinalIgnoreCase);
        if (!sameIdentity)
        {
            // Remove old entry first when identity changed.
            DeleteEntry(original);
        }

        using var verbKey = shell.CreateSubKey(updated.Verb, true) ?? throw new InvalidOperationException("No se pudo crear la clave de la entrada.");
        // Set display name as default value only when it's different from key name; keep it simple.
        if (!string.IsNullOrWhiteSpace(updated.DisplayName))
        {
            verbKey.SetValue(null, updated.DisplayName, RegistryValueKind.String);
        }
        else
        {
            verbKey.SetValue(null, string.Empty, RegistryValueKind.String);
        }

        SetOrDeleteString(verbKey, "Icon", updated.Icon);
        SetOrDeleteString(verbKey, "Position", updated.Position);

        if (updated.Extended)
        {
            if (!verbKey.GetValueNames().Contains("Extended", StringComparer.OrdinalIgnoreCase))
            {
                verbKey.SetValue("Extended", string.Empty, RegistryValueKind.String);
            }
        }
        else if (verbKey.GetValueNames().Contains("Extended", StringComparer.OrdinalIgnoreCase))
        {
            verbKey.DeleteValue("Extended", false);
        }

        using var commandKey = verbKey.CreateSubKey("command", true) ?? throw new InvalidOperationException("No se pudo crear la clave de comando.");
        commandKey.SetValue(null, updated.Command ?? string.Empty, RegistryValueKind.String);
    }

    public static void DeleteEntry(ContextMenuEntry entry)
    {
        if (entry.Scope == ContextMenuScope.LocalMachine && !IsAdministratorProcess())
        {
            throw new UnauthorizedAccessException("Para modificar HKLM (todos los usuarios) abre el Editor del Registro como administrador.");
        }

        using var root = OpenRoot(entry.Scope, writable: true);
        var shellPath = $@"Software\Classes\{entry.Location.RelativePath}";
        using var shell = root.OpenSubKey(shellPath, writable: true);
        if (shell is null)
        {
            return;
        }

        shell.DeleteSubKeyTree(entry.Verb, false);
    }

    public static bool IsAdministratorProcess()
    {
        using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }

    private static RegistryKey OpenRoot(ContextMenuScope scope, bool writable)
    {
        var hive = scope == ContextMenuScope.CurrentUser ? RegistryHive.CurrentUser : RegistryHive.LocalMachine;
        return RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
    }

    private static void SetOrDeleteString(RegistryKey key, string name, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            key.SetValue(name, value, RegistryValueKind.String);
        }
        else if (key.GetValueNames().Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            key.DeleteValue(name, false);
        }
    }
}

