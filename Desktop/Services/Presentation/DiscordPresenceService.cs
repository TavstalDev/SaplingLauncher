using System;
using Avalonia.Controls;
using DiscordRPC;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;

namespace Tavstal.SaplingLauncher.Desktop.Services.Presentation;

/// <inheritdoc />
public class DiscordPresenceService : IDiscordPresenceService
{
    private readonly IBeaconLogger<DiscordPresenceService> _logger;
    private readonly DiscordRpcClient? _rpcClient;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DiscordPresenceService" /> class.
    /// </summary>
    /// <param name="logger">Logger used to record Discord presence errors.</param>
    public DiscordPresenceService(IBeaconLogger<DiscordPresenceService> logger)
    {
        _logger = logger;
        if (Design.IsDesignMode)
        {
            _logger.LogWarning("Design mode is active, skipping RPC setup to prevent issues.");
            return;
        }

        _rpcClient = new DiscordRpcClient("1178002101561995416");
        _rpcClient.Initialize();
        _rpcClient.SetPresence(new RichPresence
        {
            Details = "Starting...",
            Timestamps = Timestamps.Now,
            Assets = new Assets { LargeImageKey = "logo", LargeImageText = "Sapling Launcher" }
        });
    }

    /// <inheritdoc />
    public void Update(string details, Timestamps? timestamps = null)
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

            _rpcClient.SetPresence(new RichPresence
            {
                Details = details,
                Timestamps = timestamps ?? _rpcClient.CurrentPresence?.Timestamps ?? Timestamps.Now
            });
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
}
