using System;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI;
using ReactiveUI.Primitives;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Services;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Views;

/// <summary>
///     The window used to view and change the settings of a game instance.
/// </summary>
public partial class EditInstanceWindow : LauncherWindow<EditInstanceViewModel>
{
    private readonly IDiscordPresenceService _discordPresenceService = null!;
    private readonly IEventService _eventService = null!;
    private readonly string _instanceId = null!;
    private Button _selectedInstanceTab;

    /// <summary>
    ///     Initializes a new instance of the <see cref="EditInstanceWindow" /> class.
    /// </summary>
    public EditInstanceWindow()
    {
        InitializeComponent();
        _selectedInstanceTab = LogsTabBtn;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="EditInstanceWindow" /> class with the
    ///     given view model and services.
    /// </summary>
    /// <param name="viewModel">The view model that controls the window.</param>
    /// <param name="eventService">The service used to raise application events.</param>
    /// <param name="discordPresenceService">The service used to update the Discord presence.</param>
    /// <param name="bitmapService">The service used to load and release bitmaps.</param>
    [RequiresUnreferencedCode(
        "Trimming may break this functionality if not configured to preserve the necessary members.")]
    public EditInstanceWindow(EditInstanceViewModel viewModel,
        IEventService eventService, IDiscordPresenceService discordPresenceService,
        IBitmapService bitmapService) : base(bitmapService)
    {
        InitializeComponent();
        _selectedInstanceTab = LogsTabBtn;

        if (Design.IsDesignMode)
            return;

        _eventService = eventService;
        _discordPresenceService = discordPresenceService;
        _instanceId = viewModel.Instance.Id;
        DataContext = viewModel;

        this.WhenActivated(disposables =>
        {
            DataContext.CloseWindowInteraction.RegisterHandler(action =>
            {
                Close();
                action.SetOutput(Unit.Default);
                return Task.CompletedTask;
            }).DisposeWith(disposables);
            DataContext.TabSwitchInteraction.RegisterHandler(action =>
            {
                HandleTabSwitch(action.Input);
                action.SetOutput(Unit.Default);
                return Task.CompletedTask;
            }).DisposeWith(disposables);
        });
    }

    /// <summary>
    ///     Sets the Discord presence to show that an instance is being edited.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        _discordPresenceService.Update(ERpcState.Editing);
    }

    /// <summary>
    ///     Resets the Discord presence and tells listeners that the instance changed.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _discordPresenceService.Update(ERpcState.Browsing);
        _eventService.RaiseInstanceUpdated(_instanceId);
    }

    private void HandleTabSwitch(EEditInstanceTab tab)
    {
        if (DataContext is not { } viewModel)
            return;

        if (viewModel.EditInstanceTab == tab)
            return;

        viewModel.EditInstanceTab = tab;
        _selectedInstanceTab.Classes.Remove("SettingsTabBtnActive");

        _selectedInstanceTab = tab switch
        {
            EEditInstanceTab.Logs => LogsTabBtn,
            EEditInstanceTab.JarMods => JarModsTabBtn,
            EEditInstanceTab.Mods => ModsTabBtn,
            EEditInstanceTab.ResourcePacks => ResourcePacksTabBtn,
            EEditInstanceTab.ShaderPacks => ShaderPacksTabBtn,
            EEditInstanceTab.Worlds => WorldsTabBtn,
            EEditInstanceTab.Servers => ServersTabBtn,
            EEditInstanceTab.Screenshots => ScreenshotsTabBtn,
            EEditInstanceTab.Settings => SettingsTabBtn,
            _ => _selectedInstanceTab
        };

        _selectedInstanceTab.Classes.Add("SettingsTabBtnActive");
    }
}
