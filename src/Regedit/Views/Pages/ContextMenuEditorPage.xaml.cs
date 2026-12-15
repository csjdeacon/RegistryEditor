// ------------------------------------------------------------
// Copyright (c) Jiri Polasek. All rights reserved.
// ------------------------------------------------------------

using JPSoftworks.Regedit.Dialogs;
using JPSoftworks.Regedit.Infrastructure;
using JPSoftworks.Regedit.ViewModels.Tools;
using JPSoftworks.Regedit.Views.Shell;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace JPSoftworks.Regedit.Views.Pages;

public sealed partial class ContextMenuEditorPage : Page
{
    private readonly MainWindow _window;

    internal ContextMenuEditorTab ViewModel { get; }

    internal Button MenuButton => this.PageHeader.MenuButton;

    internal ContextMenuEditorPage(MainWindow window, ContextMenuEditorTab viewModel)
    {
        this._window = window;
        this.ViewModel = viewModel;
        this.InitializeComponent();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => this.ViewModel.Refresh();

    private void OpenKey_Click(object sender, RoutedEventArgs e)
    {
        if (this.ViewModel.SelectedEntry is { } entry)
        {
            this._window.ViewModel.OpenBrowser(entry.ToRegistryLocation());
        }
    }

    private async void New_Click(object sender, RoutedEventArgs e)
    {
        var location = this.ViewModel.SelectedLocationFilter.Id == ContextMenuLocationFilter.All.Id
            ? ContextMenuEditorTab.Locations[0]
            : ContextMenuEditorTab.Locations.FirstOrDefault(l => l.Id == this.ViewModel.SelectedLocationFilter.Id) ?? ContextMenuEditorTab.Locations[0];
        var scope = this.ViewModel.SelectedScopeFilter.Id == "HKLM" ? ContextMenuScope.LocalMachine : ContextMenuScope.CurrentUser;

        var draft = new ContextMenuEntry
        {
            Location = location,
            Scope = scope,
            Verb = string.Empty,
            DisplayName = string.Empty,
            Command = string.Empty,
            Icon = string.Empty,
            Position = string.Empty,
            Extended = false
        };

        await this.ShowEditorAsync(null, draft);
    }

    private async void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (this.ViewModel.SelectedEntry is { } entry)
        {
            await this.ShowEditorAsync(entry, entry);
        }
    }

    private async void EntriesList_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        if (this.ViewModel.SelectedEntry is { } entry)
        {
            await this.ShowEditorAsync(entry, entry);
        }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (this.ViewModel.SelectedEntry is not { } entry)
        {
            return;
        }

        if (entry.Scope == ContextMenuScope.LocalMachine && !ContextMenuEditorTab.IsAdministratorProcess())
        {
            await this.ShowAdminWarningAsync();
            return;
        }

        var confirm = new AppDialog(
            "Eliminar entrada",
            $"¿Quieres eliminar \"{entry.DisplayName}\" ({entry.Verb}) de {entry.LocationName}?\n\nClave: {entry.FullKeyPath}\n\nEsta acción elimina la clave del Registro correspondiente.",
            "Eliminar",
            "Cancelar",
            defaultButton: ContentDialogButton.Close);
        if (await this._window.Dialogs.ShowAsync(confirm) != ContentDialogResult.Primary)
        {
            return;
        }

        try
        {
            ContextMenuEditorTab.DeleteEntry(entry);
            this.ViewModel.Refresh();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException or InvalidOperationException)
        {
            this._window.Logger.LogFailure(LogLevel.Warning, "Delete context menu entry", ex);
            await this._window.Dialogs.ShowAsync(new AppDialog("No se pudo eliminar la entrada", ex.Message, close: "Aceptar", defaultButton: ContentDialogButton.Close));
        }
    }

    private async Task ShowEditorAsync(ContextMenuEntry? original, ContextMenuEntry seed)
    {
        var nameBox = new TextBox { Header = "Nombre visible", Text = seed.DisplayName, PlaceholderText = "Abrir con Mi Programa" };
        var verbBox = new TextBox { Header = "Nombre de clave (identificador)", Text = seed.Verb, PlaceholderText = "MiPrograma.Abrir" };
        var commandBox = new TextBox { Header = "Comando", Text = seed.Command, PlaceholderText = "\"C:\\\\Ruta\\\\Programa.exe\" \"%1\"" };
        var iconBox = new TextBox { Header = "Icono (opcional)", Text = seed.Icon, PlaceholderText = "\"C:\\\\Ruta\\\\Programa.exe\",0" };
        var positionBox = new ComboBox { Header = "Posición (opcional)", HorizontalAlignment = HorizontalAlignment.Stretch };
        positionBox.Items.Add("(predeterminada)");
        positionBox.Items.Add("Top");
        positionBox.Items.Add("Bottom");
        positionBox.SelectedItem = string.IsNullOrWhiteSpace(seed.Position) ? "(predeterminada)" : seed.Position;
        if (positionBox.SelectedItem is null)
        {
            positionBox.Items.Add(seed.Position);
            positionBox.SelectedItem = seed.Position;
        }

        var extendedBox = new CheckBox { Content = "Mostrar solo al pulsar Mayús (menú extendido)", IsChecked = seed.Extended };

        var locationBox = new ComboBox { Header = "Ubicación", HorizontalAlignment = HorizontalAlignment.Stretch, DisplayMemberPath = "Name" };
        foreach (var location in ContextMenuEditorTab.Locations)
        {
            locationBox.Items.Add(location);
        }
        locationBox.SelectedItem = ContextMenuEditorTab.Locations.FirstOrDefault(l => l.Id == seed.Location.Id) ?? ContextMenuEditorTab.Locations[0];

        var scopeBox = new ComboBox { Header = "Ámbito", HorizontalAlignment = HorizontalAlignment.Stretch };
        scopeBox.Items.Add("HKCU (solo usuario actual)");
        scopeBox.Items.Add("HKLM (todos los usuarios, requiere administrador)");
        scopeBox.SelectedIndex = seed.Scope == ContextMenuScope.LocalMachine ? 1 : 0;

        var isEdit = original is not null;
        if (isEdit)
        {
            // Keep identity changes explicit but simple: allow editing; moving scope/location/verb creates a new entry and removes old.
            locationBox.IsEnabled = true;
            scopeBox.IsEnabled = true;
        }

        var warning = new InfoBar
        {
            IsOpen = true,
            IsClosable = false,
            Severity = InfoBarSeverity.Warning,
            Message = "Si eliges HKLM, el cambio afecta a todos los usuarios. Se requiere abrir el Editor del Registro como administrador."
        };

        var panel = new StackPanel { Spacing = 10, MinWidth = 520 };
        panel.Children.Add(nameBox);
        panel.Children.Add(verbBox);
        panel.Children.Add(commandBox);
        panel.Children.Add(iconBox);
        panel.Children.Add(positionBox);
        panel.Children.Add(extendedBox);
        panel.Children.Add(locationBox);
        panel.Children.Add(scopeBox);
        panel.Children.Add(warning);

        var title = isEdit ? "Editar entrada del menú contextual" : "Nueva entrada del menú contextual";
        var primary = isEdit ? "Guardar" : "Crear";
        var layout = new DialogLayout(title, panel, primary, "Cancelar")
        {
            CanAccept = true
        };

        void Validate()
        {
            layout.CanAccept = !string.IsNullOrWhiteSpace(verbBox.Text) && !string.IsNullOrWhiteSpace(commandBox.Text);
        }

        verbBox.TextChanged += (_, _) => Validate();
        commandBox.TextChanged += (_, _) => Validate();
        Validate();

        var result = await this._window.Dialogs.ShowAsync(layout);
        if (result != ContentDialogResult.Primary)
        {
            return;
        }

        var selectedLocation = locationBox.SelectedItem as ContextMenuLocation ?? seed.Location;
        var scope = scopeBox.SelectedIndex == 1 ? ContextMenuScope.LocalMachine : ContextMenuScope.CurrentUser;
        var verb = SanitizeVerb(verbBox.Text);
        var displayName = nameBox.Text?.Trim() ?? string.Empty;
        var command = commandBox.Text?.Trim() ?? string.Empty;
        var icon = iconBox.Text?.Trim() ?? string.Empty;
        var position = positionBox.SelectedItem as string ?? string.Empty;
        if (position == "(predeterminada)")
        {
            position = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(verb) || string.IsNullOrWhiteSpace(command))
        {
            return;
        }

        if (scope == ContextMenuScope.LocalMachine && !ContextMenuEditorTab.IsAdministratorProcess())
        {
            await this.ShowAdminWarningAsync();
            return;
        }

        var updated = new ContextMenuEntry
        {
            Location = selectedLocation,
            Scope = scope,
            Verb = verb,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? verb : displayName,
            Command = command,
            Icon = icon,
            Position = position,
            Extended = extendedBox.IsChecked == true
        };

        try
        {
            var originalEntry = original ?? new ContextMenuEntry { Location = selectedLocation, Scope = scope, Verb = "__none__" };
            if (original is null)
            {
                // New entry: do not try to delete placeholder; SaveEntry would only delete when identity differs.
                // Ensure identity differs by making original impossible to match.
                originalEntry = new ContextMenuEntry { Location = new ContextMenuLocation("__new__", "__new__", "__new__"), Scope = scope, Verb = Guid.NewGuid().ToString("N") };
            }

            ContextMenuEditorTab.SaveEntry(originalEntry, updated);
            this.ViewModel.Refresh();
            this.ViewModel.SelectedEntry = this.ViewModel.Entries.FirstOrDefault(e => string.Equals(e.FullKeyPath, updated.FullKeyPath, StringComparison.OrdinalIgnoreCase));
            this.ViewModel.Status = isEdit ? "Entrada actualizada." : "Entrada creada.";
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException or InvalidOperationException or ArgumentException)
        {
            this._window.Logger.LogFailure(LogLevel.Warning, "Save context menu entry", ex);
            await this._window.Dialogs.ShowAsync(new AppDialog("No se pudo guardar la entrada", ex.Message, close: "Aceptar", defaultButton: ContentDialogButton.Close));
        }
    }

    private async Task ShowAdminWarningAsync()
    {
        var dialog = new AppDialog(
            "Se requiere administrador",
            "Para modificar entradas en HKLM (todos los usuarios) debes abrir el Editor del Registro como administrador.\n\nPuedes usar «Abrir como administrador» desde la barra de título o el menú de la aplicación, o crear la entrada en HKCU para tu usuario actual.",
            close: "Aceptar",
            defaultButton: ContentDialogButton.Close);
        await this._window.Dialogs.ShowAsync(dialog);
    }

    private static string SanitizeVerb(string? text)
    {
        var value = (text ?? string.Empty).Trim();
        if (value.Length == 0)
        {
            return string.Empty;
        }

        foreach (var c in System.IO.Path.GetInvalidFileNameChars())
        {
            value = value.Replace(c, '_');
        }

        return value.Replace('\\', '_').Replace('/', '_');
    }
}
