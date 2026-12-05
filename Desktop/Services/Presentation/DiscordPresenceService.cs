using System;
using Avalonia.Controls;
using DiscordRPC;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Services.Localization;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;

namespace Tavstal.SaplingLauncher.Desktop.Services.Presentation;

/// <inheritdoc />
public class DiscordPresenceService : IDiscordPresenceService
{
    private readonly IBeaconLogger<DiscordPresenceService> _logger;
    private readonly ILauncherStore _launcherStore;
    private readonly IEventService _eventService;
    private readonly ITranslationService _translation;
    private readonly DiscordRpcClient? _rpcClient;
    private ERpcState _state = ERpcState.Starting;
    private Timestamps _timeStamp = Timestamps.Now;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DiscordPresenceService" /> class.
    /// </summary>
    /// <param name="logger">Logger used to record Discord presence errors.</param>
    /// <param name="launcherStore">The store for launcher data.</param>
    /// <param name="eventService">The service that raises launcher events.</param>
    /// <param name="translationService">The service that translates text.</param>
    public DiscordPresenceService(IBeaconLogger<DiscordPresenceService> logger,
        ILauncherStore launcherStore, IEventService eventService,
        ITranslationService translationService)
    {
        _logger = logger;
        _launcherStore = launcherStore;
        _eventService = eventService;
        _translation = translationService;
        if (Design.IsDesignMode)
        {
            _logger.LogWarning("Design mode is active, skipping RPC setup to prevent issues.");
            return;
        }

        _rpcClient = new DiscordRpcClient("1178002101561995416");
        _rpcClient.Initialize();
        _eventService.OnRpcToggle += OnRPCToggle;
        Update(_state, Timestamps.Now);
    }

    private void OnRPCToggle(bool newValue)
    {
        if (_rpcClient == null)
            return;

        if (!newValue)
        {
            Clear();
            return;
        }

        _rpcClient.SetPresence(new RichPresence
        {
            Details = GetTranslation(_state),
            Timestamps = _timeStamp,
            Assets = new Assets { LargeImageKey = "logo", LargeImageText = "Sapling Launcher" }
        });
        _rpcClient.Invoke();
    }

    /// <inheritdoc />
    public void Update(ERpcState state, Timestamps? timestamps = null)
    {
        try
        {
            if (_rpcClient == null)
            {
                _logger.LogError("Discord RPC client is not initialized or disposed.");
                return;
            }

            if (_rpcClient.IsDisposed)
            {
                _logger.LogError("Discord RPC client has been disposed.");
                return;
            }

            if (!_launcherStore.GetSettings()!.Launcher.EnableDiscordRpc)
            {
                Clear();
                return;
            }

            _state = state;
            _timeStamp = timestamps ?? Timestamps.Now;

            _rpcClient.SetPresence(new RichPresence
            {
                Details = GetTranslation(state),
                Timestamps = timestamps ?? _rpcClient.CurrentPresence?.Timestamps ?? Timestamps.Now,
                Assets = new Assets { LargeImageKey = "logo", LargeImageText = "Sapling Launcher" }
            });
            _rpcClient.Invoke();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured while trying to update Discord presence.");
        }
    }

    /// <inheritdoc />
    public void Clear()
    {
        try
        {
            if (_rpcClient == null)
            {
                _logger.LogError("Discord RPC client is not initialized or disposed.");
                return;
            }

            if (_rpcClient.IsDisposed)
            {
                _logger.LogError("Discord RPC client has been disposed.");
                return;
            }

            _rpcClient.SetPresence(null);
            _rpcClient.Invoke();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured while clearing Discord presence.");
        }
    }

    private string GetTranslation(ERpcState state)
    {
        return state switch
        {
            ERpcState.Starting => _translation.Translate("discord.rpc.starting"),
            ERpcState.Browsing => _translation.Translate("discord.rpc.browsing"),
            ERpcState.Creating => _translation.Translate("discord.rpc.creating"),
            ERpcState.Editing => _translation.Translate("discord.rpc.editing"),
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}
