// ------------------------------------------------------------
// Copyright (c) Jiri Polasek. All rights reserved.
// ------------------------------------------------------------

using JPSoftworks.Regedit.Core.Journal;
using JPSoftworks.Regedit.Core.Registry;
using JPSoftworks.Regedit.Core.Search;
using JPSoftworks.Regedit.Core.Snapshots;
using JPSoftworks.Regedit.Core.Workspaces;


namespace JPSoftworks.Regedit.Models.Tools;

internal static class ToolPresentation
{
    internal const string AnomalyScanDescription
        = "Comprueba nombres en busca de NUL incrustados, espacios en los bordes y caracteres de control, y detecta valores con formato incorrecto, vínculos rotos y copias de VirtualStore.";

    internal const string RemoteKeyNameScanCoverage = "Las comprobaciones de NUL incrustados en nombres de claves solo están disponibles en ramas locales.";

    internal const string FluentSystemIconsFontFamily = "/Assets/Fonts/FluentSystemIcons-Regular.ttf#FluentSystemIcons-Regular";

    internal static readonly ToolChoice[] Tools =
    [
        new(ToolKind.Favorites, "Favoritos", "Favoritos", "\uE728"),
        new(ToolKind.Watches, "Vigilancias", "Vigilancias", "\uE7B3"),
        new(ToolKind.Journal, "Diario", "Diario de cambios", "\uE81C"),
        new(ToolKind.Notes, "Notas", "Notas", "\uF56B"),
        new(ToolKind.Agent, "Chat del agente", "Chat del agente", "\uE8BD")
    ];

    internal static ToolChoice Choice(this ToolKind kind)
    {
        return Tools.First(tool => tool.Kind == kind);
    }

    internal static string Address(RegistryLocation? location)
    {
        return location is null
            ? "Selecciona una pestaña del Registro"
            : location.Address + (location.View == Microsoft.Win32.RegistryView.Registry32 ? " · 32 bits" : " · 64 bits");
    }

    internal static string SearchOptionsText(SearchOptions options)
    {
        if (options.FindAnomalies)
        {
            return AnomalyScanDescription;
        }

        var fields = new[]
        {
            options.Keys ? "Nombres de claves" : null, options.Values ? "Nombres de valores" : null, options.Data ? "Datos del valor" : null,
            options.Notes ? "Notas" : null
        };
        var types = options.Types is { Length: > 0 }
            ? string.Join(", ", options.Types.Select(type => new RegistryValue(string.Empty, type, []).TypeName))
            : "Todos";
        return "Buscar en: "
               + string.Join(", ", fields.Where(field => field is not null))
               + "\nCoincidencia: "
               + (options.MatchCase ? "Distinguir mayúsculas y minúsculas" : "No distinguir mayúsculas y minúsculas")
               + " · "
               + (options.Whole ? "Texto completo" : "Subcadena")
               + "\nTipos de valor: "
               + types
               + (options.Activity == SearchActivity.None
                   ? string.Empty
                   : "\nMi actividad: "
                     + options.Activity
                     + (options.ActivityWithin is { } within ? " · en los últimos " + SearchQueryText.FormatWindow(within) : string.Empty))
               + (options.KeyModified is { } modified
                   ? "\nÚltima modificación de la clave: " + SearchQueryText.FormatKeyModified(modified)
                   : string.Empty);
    }

    internal static IEnumerable<ToolComparison> WorkspaceComparisons(RegistryWorkspace workspace)
    {
        if (workspace.Tabs.Length > 0)
        {
            yield return new ToolComparison(string.Empty, string.Join("\n", workspace.Tabs.Select(Address)), string.Empty, "Pestañas");
        }

        if (workspace.Searches.Length > 0)
        {
            yield return new ToolComparison(
                string.Empty, string.Join("\n", workspace.Searches.Select(search => search.Name)), string.Empty, "Búsquedas guardadas");
        }

        if (workspace.Watches.Length > 0)
        {
            yield return new ToolComparison(
                string.Empty,
                string.Join(
                    "\n",
                    workspace.Watches.Select(watch =>
                        Address(watch.Location)
                        + (watch.ValueName is { } name ? " · Valor: " + (name.Length == 0 ? "(Default)" : name) : " · Rama"))),
                string.Empty, "Vigilancias");
        }
    }

    internal static (string Title, string Description) EmptyState(ToolKind tool, bool searching)
    {
        if (searching)
        {
            return ("No hay coincidencias", "Prueba con otro nombre o ruta del Registro.");
        }

        return tool switch
        {
            ToolKind.Watches => ("Aún no hay observaciones", "Inicia una vigilancia para ver cambios en esta rama."),
            ToolKind.Notes => ("Aún no hay notas", "Selecciona una clave del Registro para escribir tu primera nota."),
            _ => ("No hay ediciones registradas", "Las ediciones realizadas por esta aplicación aparecen aquí.")
        };
    }

    internal static string Glyph(string tool)
    {
        return tool switch
        {
            "Folder" => "\uE8B7",
            "Favorite" => "\uE734",
            "Favorites" => "\uE728",
            "Watches" => "\uE7B3",
            "Note" or "Notes" => "\uF56B",
            "Saved search" => "\uE721",
            "Workspace" => "\uE8F1",
            _ => "\uE81C"
        };
    }

    internal static string JournalGlyph(JournalOperation operation)
    {
        return operation switch
        {
            JournalOperation.CreateKey or JournalOperation.CopyKey => "\uE8B7",
            JournalOperation.RenameKey or JournalOperation.RenameValue => "\uE8AC",
            JournalOperation.DeleteKey or JournalOperation.DeleteValue => "\uE74D",
            JournalOperation.CreateValue => "\uE710",
            JournalOperation.EditValue => "\uE70F",
            JournalOperation.Revert => "\uE7A7",
            JournalOperation.Activity => "\uE946",
            _ => "\uE81C"
        };
    }

    internal static string JournalIconStyleKey(JournalEntry entry)
    {
        return entry switch
        {
            { Error: not null } => "JournalFailedIconStyle",
            { After: null } => "JournalEditedIconStyle",
            { OperationKind: JournalOperation.CreateKey or JournalOperation.CopyKey or JournalOperation.CreateValue } =>
                "JournalCreatedIconStyle",
            { OperationKind: JournalOperation.EditValue } => "JournalEditedIconStyle",
            { OperationKind: JournalOperation.RenameKey or JournalOperation.RenameValue } => "JournalRenamedIconStyle",
            { OperationKind: JournalOperation.DeleteKey or JournalOperation.DeleteValue } => "JournalFailedIconStyle",
            { OperationKind: JournalOperation.Revert } => "JournalRevertedIconStyle",
            _ => "ToolIconStyle"
        };
    }

    internal static string JournalTarget(JournalEntry entry)
    {
        var names = entry.Before.SelectMany(state => state.Scope.ValueNames ?? []).Select(name => name.Length == 0 ? "(Default)" : name)
            .ToArray();
        return entry.Path + (names.Length == 0 ? string.Empty : " · " + string.Join(", ", names));
    }

    public static string DayLabel(DateTimeOffset time, DateTime today)
    {
        var day = time.LocalDateTime.Date;
        return day == today.Date ? "Hoy" : day == today.Date.AddDays(-1) ? "Ayer" : day.ToString("D");
    }

    public static string JournalStatus(JournalEntry entry, bool reverted)
    {
        return entry.Status + (reverted ? " · Revertida" : entry.Reverts is not null ? " · Edición de reversión" : string.Empty);
    }

    public static ToolComparison Compare(RegistryDifference change)
    {
        return new ToolComparison(
            change.Location.Address + (change.Before is not null || change.After is not null ? "\n" + change.Name : string.Empty),
            ValuePreview(
                change.Before,
                change.Kind == RegistryChangeKind.KeyRemoved ? "La clave existe" :
                change.Kind == RegistryChangeKind.KeyAdded ? "La clave no existe" : "El valor no existe"),
            ValuePreview(
                change.After,
                change.Kind == RegistryChangeKind.KeyAdded ? "La clave existe" :
                change.Kind == RegistryChangeKind.KeyRemoved ? "La clave no existe" : "El valor no existe"), BeforeValue: change.Before,
            AfterValue: change.After);
    }

    public static string ValuePreview(RegistryValue? value, string fallback = "El valor no existe")
    {
        return value is null ? fallback : $"{value.DisplayName}\n{value.TypeName} · {value.Data.Length:N0} bytes\n{value.DisplayPreview}";
    }
}
