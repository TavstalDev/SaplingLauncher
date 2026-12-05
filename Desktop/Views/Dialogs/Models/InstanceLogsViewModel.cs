using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DynamicData;
using ReactiveUI.Binding;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Services;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;

namespace Tavstal.SaplingLauncher.Desktop.Views.Dialogs.Models;

/// <summary>
///     The view model of the window that shows instance logs.
/// </summary>
public partial class InstanceLogsViewModel : LauncherObservableObject
{
    private readonly IEventService _eventService = null!;
    private readonly IFilePickerService _filePickerService = null!;
    private readonly string _instanceId;
    private readonly ILauncherStore _launcherStore = null!;
    private readonly IBeaconLogger _logger = null!;

    /// <summary>
    ///     Creates a new instance logs view model for the designer.
    /// </summary>
    public InstanceLogsViewModel()
    {
        _instanceId = string.Empty;
        InstanceName = "Design Instance";
    }

    /// <summary>
    ///     Creates a new instance logs view model for the given instance.
    /// </summary>
    /// <param name="instanceId">The ID of the instance whose logs are shown.</param>
    /// <param name="logger">The logger used to report errors.</param>
    /// <param name="launcherStore">The store that provides instance data.</param>
    /// <param name="eventService">The service that provides log messages.</param>
    /// <param name="filePickerService">The service used to copy logs to the clipboard.</param>
    public InstanceLogsViewModel(string instanceId, IBeaconLogger<InstanceLogsViewModel> logger,
        ILauncherStore launcherStore, IEventService eventService, IFilePickerService filePickerService)
    {
        _instanceId = instanceId;

        if (Design.IsDesignMode)
            return;

        _logger = logger;
        _launcherStore = launcherStore;
        _eventService = eventService;
        _filePickerService = filePickerService;

        _ = InitAsync();
    }

    private async Task InitAsync(CancellationToken cancellationToken = default)
    {
        var instances = await _launcherStore.GetInstancesAsync(cancellationToken);
        var currentInstance = instances.FirstOrDefault(x => x.Id == _instanceId);
        if (currentInstance == null)
        {
            _logger.LogError($"Instance with ID '{_instanceId}' not found.");
            throw new KeyNotFoundException($"Instance with ID '{_instanceId}' not found.");
        }

        InstanceName = currentInstance.Name;
        GameDirectory = currentInstance.GameDirectory;

        // Logging setup
        _eventService.OnInstanceLogged += OnInstanceLogged;
        Logs.Clear();
        Logs.AddRange(_eventService.GetInstanceLogs(_instanceId).Split("\n"));
        if (Logs.Count > 0)
            await Dispatcher.UIThread.Invoke(async () => await LogsScrollToEnd.Handle(Unit.Default));
    }

    private void OnInstanceLogged(string instanceId, string logMessage)
    {
        if (instanceId != _instanceId)
            return;

        string msg = logMessage.Trim();
        if (msg.EndsWith("\n \n"))
            msg = msg.Substring(0, msg.Length - 3);
        else if (msg.EndsWith("\n"))
            msg = msg.Substring(0, msg.Length - 1);

        Logs.Add(msg);
        Dispatcher.UIThread.Invoke(async () => await LogsScrollToEnd.Handle(Unit.Default));
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _logger.LogDebug("Freeing memory in EditInstanceViewModel...");
        _eventService.OnInstanceLogged -= OnInstanceLogged;

        InstanceName = string.Empty;
        GameDirectory = null;
        Logs.Clear();
    }

    [RelayCommand]
    private async Task ScrollLogsToEnd()
    {
        await LogsScrollToEnd.Handle(Unit.Default);
    }

    [RelayCommand]
    private async Task CopyLogs()
    {
        await _filePickerService.SetClipboardTextAsync(string.Join("\n", Logs));
    }

    [RelayCommand]
    private void ClearLogs()
    {
        Logs.Clear();
        _eventService.CleareInstanceLogs(_instanceId);
    }

    [RelayCommand]
    private async Task CloseWindow()
    {
        await CloseWindowInteraction.Handle(Unit.Default);
    }

    #region Interactions

    /// <summary>
    ///     Interaction that asks the view to close the window.
    /// </summary>
    public Interaction<Unit, Unit> CloseWindowInteraction { get; } = new();

    /// <summary>
    ///     Interaction that asks the view to scroll the logs to the end.
    /// </summary>
    public Interaction<Unit, Unit> LogsScrollToEnd { get; } = new();

    #endregion

    #region Observable Properties

    /// <summary>
    ///     Gets or sets the name of the instance.
    /// </summary>
    [ObservableProperty]
    public partial string InstanceName { get; set; } = null!;

    /// <summary>
    ///     Gets or sets the game directory of the instance.
    /// </summary>
    [ObservableProperty]
    public partial string? GameDirectory { get; set; }

    /// <summary>
    ///     The log lines shown in the window.
    /// </summary>
    public ObservableCollection<string> Logs { get; set; } = [];

    #endregion
}
