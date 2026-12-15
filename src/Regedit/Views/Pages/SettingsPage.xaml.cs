// ------------------------------------------------------------
// Copyright (c) Jiri Polasek. All rights reserved.
// ------------------------------------------------------------

using CommunityToolkit.WinUI.Controls;
using JPSoftworks.Regedit.Dialogs;
using JPSoftworks.Regedit.Infrastructure;
using JPSoftworks.Regedit.Models.Settings;
using JPSoftworks.Regedit.Services;
using JPSoftworks.Regedit.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;

namespace JPSoftworks.Regedit.Views.Pages;

public sealed partial class SettingsPage : Page
{
    private readonly Func<Task<bool>> _confirmExperimentalTerminal;
    private int _focusRequest;
    private (FrameworkElement Target, RoutedEventHandler Handler)? _pendingFocus;

    internal SettingsViewModel ViewModel { get; }

    internal Button MenuButton => this.PageHeader.MenuButton;

    private string AppVersion => $"Version {typeof(SettingsPage).Assembly.GetName().Version?.ToString(3)}";

    private Visibility TerminalSettingsVisibility => Visibility.Visible;

    internal SettingsPage(
        SettingsViewModel viewModel,
        Func<Task<bool>> confirmExperimentalTerminal,
        AgentChatStore? agentStore,
        WindowDialogPresenter dialogs)
    {
        this.ViewModel = viewModel;
        this._confirmExperimentalTerminal = confirmExperimentalTerminal;
        this.InitializeComponent();
        if (agentStore is not null)
        {
            this.AddAgentSettings(agentStore, dialogs);
        }

        this.Unloaded += (_, _) => this.CancelDeferredFocus();
        this.AddShortcutGroup(
            "Pestañas y navegación", ("Abrir el menú de la aplicación", "Alt+F"), ("Abrir Configuración", "Ctrl+,"),
            ("Abrir Atajos de teclado", "Ctrl+/"), ("Abrir Ayuda y acerca de", "F1"), ("Nueva pestaña", "Ctrl+T"),
            ("Reabrir pestaña cerrada", "Ctrl+Shift+T"), ("Cerrar pestaña", "Ctrl+W"), ("Pestaña siguiente / anterior", "Ctrl+Tab / Ctrl+Shift+Tab"),
            ("Enfocar la barra de direcciones", "Ctrl+L / Alt+D"), ("Abrir la paleta de comandos desde una pestaña del Registro", "Ctrl+Shift+P"),
            ("Abrir la paleta de comandos desde el omnibox", ">"), ("Atrás / Adelante", "Alt+Left / Alt+Right"),
            ("Atrás en la lista / seleccionar el elemento primario en el árbol", "Backspace"), ("Abrir la clave principal", "Alt+Up"),
            ("Cambiar entre HKLM y HKCU", "Ctrl+Shift+H"), ("Sincronizar árbol con la clave actual", "Alt+Shift+L"),
            ("Actualizar la clave actual", "F5"), ("Alternar entre los paneles visibles", "F6"), ("Mostrar sugerencias de teclas de la barra de herramientas", "Alt"));
        this.AddShortcutGroup(
            "Búsqueda y filtrado", ("Buscar en el Registro", "Ctrl+F"), ("Abrir búsqueda avanzada", "Ctrl+Shift+F"),
            ("Buscar desde el omnibox", "?"), ("Buscar la siguiente coincidencia", "F3"), ("Filtrar la clave actual", "Ctrl+Alt+F"),
            ("Filtrar escribiendo en la lista del Registro", "Start typing"));
        this.AddShortcutGroup(
            "Selección y edición", ("Copiar la ruta de la clave", "Ctrl+Shift+C"),
            ("Deshacer / rehacer la última edición del Registro en esta pestaña", "Ctrl+Z / Ctrl+Y"), ("Inspeccionar el valor seleccionado", "Ctrl+I"),
            ("Mostrar o cerrar el panel de detalles", "Alt+P"), ("Abrir el menú Nuevo en la lista del Registro", "Ctrl+N"),
            ("Copiar la clave o el valor seleccionado", "Ctrl+C"), ("Pegar claves o valores", "Ctrl+V"),
            ("Cambiar el nombre del elemento del Registro o favorito seleccionado", "F2"), ("Eliminar elementos del Registro seleccionados o quitar favoritos", "Eliminar"));
        this.AddShortcutGroup(
            "Herramientas y favoritos", ("Abrir / cerrar la barra lateral derecha", "F9"), ("Abrir / cerrar el panel inferior", "Ctrl+J"),
            ("Mostrar u ocultar la barra de favoritos", "Ctrl+Shift+B"), ("Abrir Favoritos en la barra lateral", "Ctrl+Shift+O"),
            ("Abrir una terminal de PowerShell", "Ctrl+;"), ("Agregar o quitar la clave seleccionada o la ubicación actual en Favoritos", "Ctrl+D"),
            ("Guardar la nota actual en Notas", "Ctrl+S"));
        this.AddShortcutGroup(
            "Editor de archivos del Registro", ("Abrir el menú Archivo", "Alt+F"), ("Abrir / guardar un archivo del Registro", "Ctrl+O / Ctrl+S"),
            ("Guardar como", "Ctrl+Shift+S"), ("Editor / dividido / vista previa / todos los cambios", "Alt+1 / Alt+2 / Alt+3 / Alt+4"),
            ("Abrir configuración del editor", "Ctrl+,"), ("Cerrar la ventana de vista previa", "Ctrl+W / Alt+F4"));
        this.AddShortcutGroup(
            "Acciones del mouse", ("Atrás / Adelante", "Mouse Back / Forward buttons"),
            ("Abrir una ubicación en una pestaña en segundo plano", "Middle-click the location"), ("Cerrar una pestaña", "Middle-click the tab"));
    }

    internal void StopTrackingBindings()
    {
        this.Bindings.StopTracking();
        foreach (var preset in this.WebSearchPresets.Items.OfType<MenuFlyoutItem>())
        {
            preset.Command = null;
        }
    }

    internal void ShowTerminalSettings() => this.ShowShortcuts(false, this.PowerShellPathBox);

    private async void FontExpander_Expanded(object? sender, EventArgs args)
    {
        await this.ViewModel.LoadFontFamiliesAsync(SystemFonts.GetFontFamilies);
    }

    private async void ExperimentalTerminal_Toggled(object sender, RoutedEventArgs args)
    {
        if (sender is not ToggleSwitch toggle || toggle.IsOn == this.ViewModel.ExperimentalTerminalEnabled)
        {
            return;
        }

        if (!toggle.IsOn)
        {
            this.ViewModel.ExperimentalTerminalEnabled = false;
            return;
        }

        toggle.IsEnabled = false;
        toggle.IsOn = false;
        try
        {
            if (await this._confirmExperimentalTerminal())
            {
                this.ViewModel.ExperimentalTerminalEnabled = true;
            }
        }
        finally
        {
            toggle.IsEnabled = true;
        }
    }

    private void AddShortcutGroup(string heading, params (string Action, string Keys)[] shortcuts)
    {
        var group = new SettingsExpander { Header = heading, IsExpanded = true };
        foreach (var shortcut in shortcuts)
        {
            group.Items.Add(
                new SettingsCard
                {
                    Header = shortcut.Action,
                    MinHeight = 44,
                    Padding = new Thickness(16, 8, 16, 8),
                    Content = new TextBlock
                    {
                        Text = shortcut.Keys,
                        FontFamily = new FontFamily("Consolas"),
                        MaxWidth = 240,
                        TextWrapping = TextWrapping.Wrap,
                        IsTextSelectionEnabled = true,
                        HorizontalAlignment = HorizontalAlignment.Right
                    }
                });
        }

        this.ShortcutGroups.Children.Add(group);
    }

    private bool ToolbarButtonChecked(ToolbarButtons selected, ToolbarButtons button)
    {
        return (selected & button) != 0;
    }

    private void ToolbarButton_Toggled(object sender, RoutedEventArgs args)
    {
        if (sender is ToggleSwitch { Tag: ToolbarButtons button } toggle
            && toggle.IsOn != this.ToolbarButtonChecked(this.ViewModel.ToolbarButtons, button))
        {
            this.ViewModel.ToggleToolbarButtonCommand.Execute(button);
        }
    }

    private void CancelDeferredFocus()
    {
        this._focusRequest++;
        if (this._pendingFocus is { } pending)
        {
            pending.Target.Loaded -= pending.Handler;
            this._pendingFocus = null;
        }
    }

    internal void ShowShortcuts(bool show, Control? focusTarget = null, FrameworkElement? scrollTarget = null)
    {
        this.CancelDeferredFocus();
        var request = this._focusRequest;
        this.SettingsScroll.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        this.ShortcutsScroll.Visibility = this.ShortcutsBackButton.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        this.PageHeader.Title = show ? "Atajos de teclado" : "Configuración";
        var target = focusTarget ?? (show ? (Control)this.ShortcutsBackButton : this.ThemeSelector);
        if (!target.IsLoaded)
        {
            this._pendingFocus = (target, Target_Loaded);
            target.Loaded += Target_Loaded;
            return;
        }

        void Target_Loaded(object sender, RoutedEventArgs args)
        {
            target.Loaded -= Target_Loaded;
            if (request == this._focusRequest)
            {
                this._pendingFocus = null;
                this.ShowShortcuts(show, target, scrollTarget);
            }
        }

        this.DispatcherQueue.TryEnqueue(
            Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
            {
                if (request != this._focusRequest || !this.IsLoaded)
                {
                    return;
                }

                if (scrollTarget is not null)
                {
                    // The initial Settings layout changes as its cards finish loading.
                    CompositionTarget.Rendered += RevealSection;
                    return;
                }

                var scroll = show ? this.ShortcutsScroll : this.SettingsScroll;
                scroll.UpdateLayout();
                scroll.ChangeView(
                    null, target == this.KeyboardShortcutsButton || target == this.AboutExpander ? scroll.ScrollableHeight : 0, null, true);
                target.Focus(FocusState.Keyboard);
                target.StartBringIntoView();
            });

        void RevealSection(object? sender, object args)
        {
            CompositionTarget.Rendered -= RevealSection;
            if (request != this._focusRequest || scrollTarget is not { IsLoaded: true } section)
            {
                return;
            }

            target.Focus(FocusState.Programmatic);
            section.StartBringIntoView(
                new BringIntoViewOptions { AnimationDesired = false, VerticalAlignmentRatio = 0, VerticalOffset = section.Margin.Top });
        }
    }

    private void KeyboardShortcuts_Click(object sender, RoutedEventArgs args)
    {
        this.ShowShortcuts(true);
    }

    internal void ShowAbout()
    {
        this.AboutExpander.IsExpanded = true;
        this.ShowShortcuts(false, this.AboutExpander);
    }

    internal void ShowToolbarButtons()
    {
        this.ToolbarButtonsExpander.IsExpanded = true;
        this.ShowShortcuts(false, this.ToolbarBackOption);
    }

    internal void ShowListSpacing()
    {
        this.ShowShortcuts(false, this.ListSpacingSlider);
    }

    internal void ShowRegistryFileEditor()
    {
        this.RegistryFileEditorExpander.IsExpanded = true;
        this.ShowShortcuts(false, this.EditorLayoutSelector);
    }

    private void ShortcutsBack_Click(object sender, RoutedEventArgs args)
    {
        this.ShowShortcuts(false, this.KeyboardShortcutsButton);
    }

    private void FontFamily_Changed(object sender, SelectionChangedEventArgs args)
    {
        if (sender is ComboBox { SelectedItem: string family } selector)
        {
            this.SetFontFamily(selector, family);
        }
    }

    private void FontFamily_Submitted(ComboBox sender, ComboBoxTextSubmittedEventArgs args)
    {
        args.Handled = true;
        this.SetFontFamily(sender, args.Text);
    }

    private void FontFamily_LostFocus(object sender, RoutedEventArgs args)
    {
        var selector = (ComboBox)sender;
        this.SetFontFamily(selector, selector.Text);
    }

    private void SetFontFamily(ComboBox selector, string family)
    {
        if (selector == this.EditorFontSelector)
        {
            this.ViewModel.EditorFontFamily = family;
        }
        else if (selector == this.TerminalFontSelector)
        {
            this.ViewModel.TerminalFontFamily = family;
        }
        else
        {
            this.ViewModel.DataFontFamily = family;
        }
    }

    internal void RevealSaveError()
    {
        this.DispatcherQueue.TryEnqueue(() => this.SaveError.StartBringIntoView());
    }

    private void WebSearchUrl_LostFocus(object sender, RoutedEventArgs args)
    {
        this.ViewModel.WebSearchUrl = ((TextBox)sender).Text;
    }

    private void WebSearchUrl_KeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key == VirtualKey.Enter)
        {
            args.Handled = true;
            this.WebSearchUrl_LostFocus(sender, args);
        }
    }

    private void Layout_SizeChanged(object sender, SizeChangedEventArgs args)
    {
        this.Layout.Padding = new Thickness(args.NewSize.Width < 760 ? 16 : 24);
    }
}
