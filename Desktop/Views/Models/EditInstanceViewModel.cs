using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReactiveUI.Binding;
using Tavstal.BeaconSDK.Enums;
using Tavstal.BeaconSDK.Helpers.Platform;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Models.Domain;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Services;
using Tavstal.SaplingLauncher.Desktop.Services.Localization;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Views.Models.EditInstance;

namespace Tavstal.SaplingLauncher.Desktop.Views.Models;

/// <summary>
///     A view model for the Edit Instance window. It holds the tabs for logs, mods, resource packs, shader packs,
///     worlds, servers, screenshots and settings.
/// </summary>
public partial class EditInstanceViewModel : LauncherObservableObject
{
    private const int MaxLogLines = 1000;

    /// <summary>
    ///     The instance that is being edited.
    /// </summary>
    public readonly InstanceModel Instance = null!;

    private readonly IEncryptionService _encryptionService = null!;
    private readonly IEventService _eventService = null!;
    private readonly IFilePickerService _filePickerService = null!;
    private readonly ILauncherStore _launcherStore = null!;
    private readonly IBeaconLogger _logger = null!;
    private readonly IScreenService _screenService = null!;
    private readonly IBitmapService _bitmapService = null!;

    /// <summary>
    ///     Occurs when the logs view should scroll to the newest line.
    /// </summary>
    public event EventHandler? OnScrollLogsToEndRequested;

    /// <summary>
    ///     Occurs when the user asks to rename a screenshot.
    /// </summary>
    public event EventHandler? OnScreenshotRenameRequested;

    /// <summary>
    ///     Occurs when the user asks to rename a world.
    /// </summary>
    public event EventHandler? OnWorldRenameRequested;

    /// <summary>
    ///     Creates an empty view model for the XAML designer.
    /// </summary>
    public EditInstanceViewModel()
    {
        JarMods = new EditInstanceViewModelJarMods();
        Mods = new EditInstanceViewModelMods();
        ResourcePacks = new EditInstanceViewModelResourcePacks();
        Screenshots = new EditInstanceViewModelScreenshots();
        Servers = new EditInstanceViewModelServers();
        Settings = new EditInstanceViewModelSettings();
        ShaderPacks = new EditInstanceViewModelShaderPacks();
        Worlds = new EditInstanceViewModelWorlds();
    }

    /// <summary>
    ///     Creates the view model for an instance and its tabs.
    /// </summary>
    /// <param name="instance">The instance to edit.</param>
    /// <param name="logger">The logger for this view model.</param>
    /// <param name="launcherStore">The store for launcher data.</param>
    /// <param name="eventService">The service that raises and listens to events.</param>
    /// <param name="bitmapService">The service that loads and releases images.</param>
    /// <param name="translationService">The service that translates text.</param>
    /// <param name="encryptionService">The service that encrypts and decrypts data.</param>
    /// <param name="screenService">The service that provides the screen size.</param>
    /// <param name="dialogService">The service that shows dialogs.</param>
    /// <param name="filePickerService">The service that opens file pickers.</param>
    [RequiresUnreferencedCode(
        "Trimming may break this functionality if not configured to preserve the necessary members.")]
    public EditInstanceViewModel(InstanceModel instance, IBeaconLogger<EditInstanceViewModel> logger,
        ILauncherStore launcherStore, IEventService eventService, IBitmapService bitmapService,
        ITranslationService translationService, IEncryptionService encryptionService,
        IScreenService screenService, IDialogService dialogService, IFilePickerService filePickerService)
    {
        if (Design.IsDesignMode)
        {
            JarMods = new EditInstanceViewModelJarMods();
            Mods = new EditInstanceViewModelMods();
            ResourcePacks = new EditInstanceViewModelResourcePacks();
            Screenshots = new EditInstanceViewModelScreenshots();
            Servers = new EditInstanceViewModelServers();
            Settings = new EditInstanceViewModelSettings();
            ShaderPacks = new EditInstanceViewModelShaderPacks();
            Worlds = new EditInstanceViewModelWorlds();
            return;
        }

        Instance = instance;
        _logger = logger;
        _launcherStore = launcherStore;
        _eventService = eventService;
        _encryptionService = encryptionService;
        _screenService = screenService;
        _filePickerService = filePickerService;
        _bitmapService = bitmapService;

        Mods = new EditInstanceViewModelMods(instance, () => GameDirectory, launcherStore, bitmapService,
            dialogService);
        Mods.OnResourcesUpdated += OnResourcesUpdated;
        JarMods = new  EditInstanceViewModelJarMods(instance, () => GameDirectory, translationService,
            filePickerService);
        ResourcePacks = new EditInstanceViewModelResourcePacks(instance, () => GameDirectory,
            launcherStore, bitmapService, dialogService);
        ResourcePacks.OnResourcesUpdated += OnResourcesUpdated;
        Screenshots = new EditInstanceViewModelScreenshots(() => GameDirectory, bitmapService, filePickerService);
        Servers = new EditInstanceViewModelServers(() => GameDirectory, bitmapService);
        Settings = new EditInstanceViewModelSettings(instance.Id, launcherStore, translationService, eventService,
            filePickerService, dialogService);
        ShaderPacks = new EditInstanceViewModelShaderPacks(instance, () => GameDirectory, launcherStore, bitmapService,
            dialogService);
        ShaderPacks.OnResourcesUpdated += OnResourcesUpdated;
        Worlds = new EditInstanceViewModelWorlds(() => GameDirectory, bitmapService, filePickerService);

        if (Design.IsDesignMode)
            return;

        _ = InitAsync().ContinueWith(t =>
        {
            if (t.IsFaulted)
                _logger.LogError(t.Exception, "Error initializing EditInstanceViewModel");
        });
    }

    /// <summary>
    ///     Manages the jar mods of the instance.
    /// </summary>
    public EditInstanceViewModelJarMods JarMods { get; }

    /// <summary>
    ///     Manages the mods of the instance.
    /// </summary>
    public EditInstanceViewModelMods Mods { get; }

    /// <summary>
    ///     Manages the resource packs of the instance.
    /// </summary>
    public EditInstanceViewModelResourcePacks ResourcePacks { get; }

    /// <summary>
    ///     Manages the screenshots of the instance.
    /// </summary>
    public EditInstanceViewModelScreenshots Screenshots { get; }

    /// <summary>
    ///     Manages the servers of the instance.
    /// </summary>
    public EditInstanceViewModelServers Servers { get; }

    /// <summary>
    ///     Manages the settings of the instance.
    /// </summary>
    public EditInstanceViewModelSettings Settings { get; }

    /// <summary>
    ///     Manages the shader packs of the instance.
    /// </summary>
    public EditInstanceViewModelShaderPacks ShaderPacks { get; }

    /// <summary>
    ///     Manages the worlds of the instance.
    /// </summary>
    public EditInstanceViewModelWorlds Worlds { get; }

    /// <summary>
    ///     Gets a value that indicates whether the launcher runs on Linux.
    /// </summary>
    public bool IsLinux => OSHelper.GetOperatingSystem() == EOperatingSystem.LINUX;

    /// <summary>
    ///     Gets the width of the screen.
    /// </summary>
    public int ScreenWidth => Design.IsDesignMode ? 950 : _screenService.ScreenSize.Width;

    /// <summary>
    ///     Gets the height of the screen.
    /// </summary>
    public int ScreenHeight => Design.IsDesignMode ? 600 : _screenService.ScreenSize.Height;

    /// <summary>
    ///     Holds the accounts that can play this instance.
    /// </summary>
    public List<AccountModel> Accounts { get; private set; } = null!;

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _logger.LogDebug("Freeing memory in EditInstanceViewModel...");
        _eventService.OnInstanceLogged -= OnInstanceLogged;

        Accounts.Clear();
        Mods.OnResourcesUpdated -= OnResourcesUpdated;
        ResourcePacks.OnResourcesUpdated -= OnResourcesUpdated;
        ShaderPacks.OnResourcesUpdated -= OnResourcesUpdated;

        InstanceName = string.Empty;
        GameDirectory = null;
        Logs.Clear();
        JarMods.Dispose();
        Mods.Dispose();
        ShaderPacks.Dispose();
        ResourcePacks.Dispose();
        Screenshots.Dispose();
        Servers.Dispose();
        Settings.Dispose();
        Worlds.Dispose();
    }

    private void OnInstanceLogged(string instanceId, string logMessage)
    {
        if (instanceId != Instance.Id)
            return;

        string msg = logMessage.Trim();
        if (msg.EndsWith("\n \n"))
            msg = msg.Substring(0, msg.Length - 3);
        else if (msg.EndsWith("\n"))
            msg = msg.Substring(0, msg.Length - 1);

        Logs.Add(msg);
        if (Logs.Count > MaxLogLines)
            Logs.RemoveAt(0);

        if (Logs.Count % 10 == 0)
            OnScrollLogsToEndRequested?.Invoke(this, EventArgs.Empty);
    }

    private async Task InitAsync(CancellationToken cancellationToken = default)
    {
        await Task.Yield();
        var accountData = await _launcherStore.GetAccountDataAsync(cancellationToken);

        InstanceName = Instance.Name;
        IsVanilla = Instance.Kind == EMinecraftKind.VANILLA;
        GameDirectory = Instance.GameDirectory;

        Accounts = [];
        foreach (var account in accountData.Accounts)
            Accounts.Add(new AccountModel(account, account.Id == accountData.SelectedAccountId, _encryptionService,
                _launcherStore, _bitmapService));


        // Logging setup
        _eventService.OnInstanceLogged += OnInstanceLogged;
        var logs = _eventService.GetInstanceLogs(Instance.Id);
        if (!string.IsNullOrEmpty(logs))
            foreach (var line in logs.Split(Environment.NewLine))
                Logs.Add(line);

        // TODO: Performance issue - initializing all tabs together can make the edit window open slowly.
        await Task.WhenAll(
            JarMods.InitAsync(cancellationToken),
            Mods.InitAsync(cancellationToken),
            ResourcePacks.InitAsync(cancellationToken),
            Screenshots.InitAsync(cancellationToken),
            Servers.InitAsync(cancellationToken),
            ShaderPacks.InitAsync(cancellationToken),
            Worlds.InitAsync(cancellationToken)
        );

        await Settings.InitAsync(Instance.ConfigModel, cancellationToken);
    }

    private void OnResourcesUpdated(object? sender, EResourceType type)
    {
        Dispatcher.UIThread.Invoke(async () =>
        {
            switch (type)
            {
                case EResourceType.ResourcePack:
                {
                    await ResourcePacks.RefreshResourcePacksAsync();
                    break;
                }
                case EResourceType.Mod:
                {
                    await Mods.RefreshModsAsync();
                    break;
                }
                case EResourceType.ShaderPack:
                {
                    await ShaderPacks.RefreshShaderPacksAsync();
                    break;
                }
            }
        });
    }

    #region Interactions

    /// <summary>
    ///     Asks the view to close the window.
    /// </summary>
    public Interaction<Unit, Unit> CloseWindowInteraction { get; } = new();

    /// <summary>
    ///     Asks the view to switch to another tab.
    /// </summary>
    public Interaction<EEditInstanceTab, Unit> TabSwitchInteraction { get; } = new();

    #endregion

    #region Observable Properties

    /// <summary>
    ///     Gets or sets the active tab in the edit instance window.
    /// </summary>
    [ObservableProperty]
    public partial EEditInstanceTab EditInstanceTab { get; set; }

    /// <summary>
    ///     Gets or sets the active tab on the instance settings page.
    /// </summary>
    [ObservableProperty]
    public partial EInstanceSettingsTab InstanceSettingsTab { get; set; }

    /// <summary>
    ///     Gets or sets the name of the instance.
    /// </summary>
    [ObservableProperty]
    public partial string InstanceName { get; set; } = Design.IsDesignMode ? "1.8.8" : string.Empty;

    /// <summary>
    ///     Gets or sets the game directory of the instance.
    /// </summary>
    [ObservableProperty]
    public partial string? GameDirectory { get; set; }

    /// <summary>
    ///     Gets or sets a value that indicates whether the instance uses the vanilla game.
    /// </summary>
    [ObservableProperty]
    public partial bool IsVanilla { get; set; }

    /// <summary>
    ///     Holds the log lines for this instance.
    /// </summary>
    public ObservableCollection<string> Logs { get; set; } = [];

    #endregion

    #region Commands

    #region Common

    [RelayCommand]
    private async Task CloseWindow()
    {
        await CloseWindowInteraction.Handle(Unit.Default);
    }

    [RelayCommand]
    private async Task SwitchTab(EEditInstanceTab tab)
    {
        await TabSwitchInteraction.Handle(tab);
    }

    #endregion

    #region Logs

    [RelayCommand]
    private Task ScrollLogsToEnd()
    {
        OnScrollLogsToEndRequested?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task CopyLogs()
    {
        await _filePickerService.SetClipboardTextAsync(string.Join(Environment.NewLine, Logs));
    }

    [RelayCommand]
    private void ClearLogs()
    {
        Logs.Clear();
        _eventService.CleareInstanceLogs(Instance.Id);
    }

    #endregion

    #region Screenshots

    [RelayCommand]
    private Task RenameScreenshot(ScreenshotModel screenshot)
    {
        OnScreenshotRenameRequested?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    #endregion

    #region Worlds

    [RelayCommand]
    private Task RenameWorld(WorldModel world)
    {
        OnWorldRenameRequested?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    #endregion

    #endregion
}
