// ------------------------------------------------------------
// Copyright (c) Jiri Polasek. All rights reserved.
// ------------------------------------------------------------

using CommunityToolkit.Mvvm.Input;
using JPSoftworks.Regedit.Controls.Shared;
using JPSoftworks.Regedit.Models.Settings;
using JPSoftworks.Regedit.Models.Tools;
using JPSoftworks.Regedit.Resources;
using JPSoftworks.Regedit.Views.Pages;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;

namespace JPSoftworks.Regedit.Views.Shell;

public sealed partial class MainWindow
{
    private readonly List<(ToolCommand Command, ToggleMenuFlyoutItem Item)> _toolMenuToggles = [];
    private MenuFlyout _favoritesMenu = null!;

    internal (ToolbarButtons Button, ToolCommand Command)[] ToolbarCommands { get; private set; } = [];

    private void InitializeToolbarCommands()
    {
        this._favoritesMenu = this.CreateFavoritesMenu();
        this.ToolbarCommands =
        [
            (ToolbarButtons.Favorites,
                new ToolCommand("Favoritos", Symbol.Favorite)
                {
                    IconSource = new FontIconSource { Glyph = "\uE728", FontSize = 16 },
                    AutomationId = "ToolbarFavorites",
                    ToolTip = "Mostrar Favoritos",
                    Command = new RelayCommand(this.ShowFavorites),
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Favorites)
                }),
            (ToolbarButtons.Notes,
                new ToolCommand("Notas", Symbol.Edit)
                {
                    IconSource = new FontIconSource
                    {
                        FontFamily = new FontFamily(ToolPresentation.FluentSystemIconsFontFamily), Glyph = "\uF56B"
                    },
                    AutomationId = "ToolbarNotes",
                    ToolTip = "Abrir Notas en la barra lateral derecha",
                    Command = new RelayCommand(() => this.ShowTools(ToolKind.Notes, true)),
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Notes)
                }),
            (ToolbarButtons.Watches,
                new ToolCommand("Vigilancias", Symbol.View)
                {
                    IconSource = new FontIconSource { Glyph = "\uE7B3" },
                    AutomationId = "ToolbarWatches",
                    ToolTip = "Abrir Vigilancias en el panel inferior",
                    Command = this.ViewModel.OpenToolCommand,
                    CommandParameter = ToolKind.Watches,
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Watches)
                }),
            (ToolbarButtons.Journal,
                new ToolCommand("Diario de cambios", Symbol.Clock)
                {
                    AutomationId = "ToolbarJournal",
                    ToolTip = "Abrir el diario de cambios en el panel inferior",
                    Command = this.ViewModel.OpenToolCommand,
                    CommandParameter = ToolKind.Journal,
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Journal)
                }),
            (ToolbarButtons.SavedSearches,
                new ToolCommand("Búsquedas guardadas", Symbol.Find)
                {
                    AutomationId = "ToolbarSavedSearches",
                    ToolTip = "Abrir búsquedas guardadas",
                    Command = this.ViewModel.OpenSavedSearchesCommand,
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.SavedSearches)
                }),
            (ToolbarButtons.Workspaces,
                new ToolCommand("Áreas de trabajo", Symbol.Folder)
                {
                    AutomationId = "ToolbarWorkspaces",
                    ToolTip = "Abrir áreas de trabajo",
                    Command = this.ViewModel.OpenWorkspacesCommand,
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Workspaces)
                }),
            (ToolbarButtons.AgentChat,
                new ToolCommand(ToolKind.Agent.Choice().Label, Symbol.Message)
                {
                    IconSourceFactory = static () => ToolRowResources.AgentChatToolIcon,
                    AutomationId = "ToolbarAgentChat",
                    ToolTip = "Abrir el chat del agente en la barra lateral derecha",
                    Command = new RelayCommand(() => this.ShowTools(ToolKind.Agent, true)),
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.AgentChat)
                }),
            (ToolbarButtons.Sidebar,
                new ToolCommand("Barra lateral derecha", Symbol.DockRight)
                {
                    AutomationId = "ToolbarSidebar",
                    ToolTip = "Mostrar u ocultar la barra lateral derecha (F9)",
                    IsToggle = true,
                    ShortcutText = "F9",
                    Command = new RelayCommand(() => this.ToggleTools()),
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.Sidebar)
                }),
            (ToolbarButtons.BottomPanel,
                new ToolCommand("Panel inferior", Symbol.DockBottom)
                {
                    AutomationId = "ToolbarBottomPanel",
                    ToolTip = "Mostrar u ocultar el panel inferior (Ctrl+J)",
                    IsToggle = true,
                    ShortcutText = "Ctrl+J",
                    Command = new RelayCommand(this.ToggleBottomPane),
                    Attach = control => this.AttachToolbarButton(control, ToolbarButtons.BottomPanel)
                })
        ];
        this.UpdateToolbarCommands();
    }

    internal void UpdateToolbarCommands()
    {
        foreach (var (button, command) in this.ToolbarCommands)
        {
            command.IsVisible = (this.Settings.ToolbarButtons & button) != 0;
            if (button == ToolbarButtons.Favorites)
            {
                command.Flyout = this.Settings.OpenFavoritesMenu ? this._favoritesMenu : null;
                command.ToolTip = this.Settings.OpenFavoritesMenu ? "Mostrar menú de Favoritos" : "Mostrar Favoritos";
            }
            else if (button == ToolbarButtons.AgentChat)
            {
                command.ShortcutText = this.IsAdministrator ? null : this.Settings.EffectiveAgentChatShortcut.ToString();
            }

            command.IsChecked = button switch
            {
                ToolbarButtons.Sidebar => this.ViewModel.IsPaneOpen,
                ToolbarButtons.BottomPanel => this.ViewModel.IsBottomPaneOpen,
                _ => false
            };
        }

        foreach (var (command, item) in this._toolMenuToggles)
        {
            item.IsChecked = command.IsChecked;
        }
    }

    internal void FillToolsMenu(
        MenuFlyout menu,
        IList<MenuFlyoutItemBase> items,
        Action<ToolbarButtons, ToolCommand, MenuFlyoutItem>? attach = null)
    {
        this.UpdateToolbarCommands();
        items.Clear();
        this._toolMenuToggles.Clear();
        foreach (var (button, command) in this.ToolbarCommands)
        {
            if (button == ToolbarButtons.AgentChat)
            {
                var usage = new MenuFlyoutItem
                {
                    Text = "Uso del Registro",
                    Icon = new FontIcon { Glyph = "\uEB05" },
                    IsEnabled = this.ViewModel.ContextLocation is { IsComputer: false }
                };
                AutomationProperties.SetAutomationId(usage, "ToolsRegistryUsage");
                usage.Click += (_, _) =>
                {
                    var location = this.ViewModel.ContextLocation;
                    this.RunAfterMenuCloses(menu, () => this.ViewModel.OpenRegistryUsage(location));
                };
                items.Add(usage);

                if (this.ViewModel.InspectionHistory is not null)
                {
                    var inspections = new MenuFlyoutItem { Text = "Inspeccionados recientemente…", Icon = new SymbolIcon(Symbol.Clock) };
                    inspections.Click += async (_, _) => await this.ShowRecentInspectionsAsync();
                    items.Add(inspections);
                }

                var contextMenuEditor = new MenuFlyoutItem
                {
                    Text = "Editor de menús contextuales…",
                    Icon = new FontIcon { Glyph = "\uE8A7" }
                };
                AutomationProperties.SetAutomationId(contextMenuEditor, "ToolsContextMenuEditor");
                contextMenuEditor.Click += (_, _) => this.RunAfterMenuCloses(menu, () => this.ViewModel.OpenContextMenuEditor());
                items.Add(contextMenuEditor);

                items.Add(this.CreatePowerShellMenuItem());
            }
            else if (button == ToolbarButtons.Sidebar)
            {
                items.Add(new MenuFlyoutSeparator());
            }

            MenuFlyoutItem item = command.IsToggle ? new ToggleMenuFlyoutItem { IsChecked = command.IsChecked } : new MenuFlyoutItem();
            item.Text = command.Label;
            item.KeyboardAcceleratorTextOverride
                = button == ToolbarButtons.Favorites ? "Ctrl+Shift+O" : command.ShortcutText ?? string.Empty;
            item.Icon = command.CreateIconSource() is { } source
                ? new IconSourceElement { IconSource = source }
                : new FontIcon { Glyph = SymbolGlyphs.Get(command.Symbol) };
            if (button == ToolbarButtons.AgentChat)
            {
                AutomationProperties.SetAutomationId(item, "ToolsAgentChat");
                item.Click += (_, _) => this.RunAfterMenuCloses(menu, () => command.Command?.Execute(command.CommandParameter));
            }
            else
            {
                item.Command = command.Command;
                item.CommandParameter = command.CommandParameter;
            }

            if (item is ToggleMenuFlyoutItem toggle)
            {
                this._toolMenuToggles.Add((command, toggle));
            }

            attach?.Invoke(button, command, item);
            items.Add(item);
        }

        items.Add(new MenuFlyoutSeparator());
        var customize = new MenuFlyoutItem { Text = "Personalizar barra de herramientas…", Icon = new SymbolIcon(Symbol.Setting) };
        customize.Click += (_, _) => this.CustomizeToolbar();
        items.Add(customize);
    }

    private void AttachToolbarButton(FrameworkElement control, ToolbarButtons button)
    {
        control.ContextFlyout = this.CreateToolbarContextMenu(button);
        if (control is ContentControl { Content: FontIcon icon })
        {
            icon.FontSize = 14;
        }

        if (control is Control toolbarButton)
        {
            toolbarButton.CornerRadius = new CornerRadius(8);
        }

        if (button == ToolbarButtons.Favorites && control is Button favoriteButton)
        {
            var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
            var star = (IconElement)favoriteButton.Content;
            var chevron = new FontIcon { Glyph = "\uE70D", FontSize = 8 };
            favoriteButton.Content = content;
            favoriteButton.Padding = new Thickness(4);
            content.Children.Add(star);
            content.Children.Add(chevron);

            void UpdateChevron()
            {
                chevron.Visibility = favoriteButton.Flyout is null ? Visibility.Collapsed : Visibility.Visible;
            }

            favoriteButton.RegisterPropertyChangedCallback(Button.FlyoutProperty, (_, _) => UpdateChevron());
            UpdateChevron();
        }
    }

    internal MenuFlyout CreateToolbarContextMenu(ToolbarButtons button = ToolbarButtons.None)
    {
        var menu = new MenuFlyout { Placement = FlyoutPlacementMode.BottomEdgeAlignedLeft };
        var customize = new MenuFlyoutItem { Text = "Personalizar", Icon = new SymbolIcon(Symbol.Setting) };
        customize.Click += (_, _) => this.CustomizeToolbar();
        menu.Items.Add(customize);
        if (button != ToolbarButtons.None)
        {
            var hide = new MenuFlyoutItem { Text = "Ocultar de la barra de herramientas", Icon = new FontIcon { Glyph = SymbolGlyphs.Get(Symbol.Cancel) } };
            hide.Click += (_, _) =>
            {
                this.Preferences.HideToolbarButtonCommand.Execute(button);
                this.DispatcherQueue.TryEnqueue(() => (this.SelectedTabContent as BrowserPage)?.FocusToolsButton());
            };
            menu.Items.Add(hide);
        }

        if (button == ToolbarButtons.Favorites)
        {
            this.AddFavoritesMenuActions(menu);
        }

        return menu;
    }

    internal void ShowListSpacing()
    {
        this.ViewModel.OpenSettingsCommand.Execute(null);
        ((SettingsPage)this.ActiveTabContent.Content).ShowListSpacing();
    }

    private void CustomizeToolbar()
    {
        this.ViewModel.OpenSettingsCommand.Execute(null);
        ((SettingsPage)this.ActiveTabContent.Content).ShowToolbarButtons();
    }
}
