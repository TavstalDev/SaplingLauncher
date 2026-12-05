using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Tavstal.BeaconSDK.Helpers.IO;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Services;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Views;

namespace Tavstal.SaplingLauncher.Desktop;

/// <summary>
///     The main Avalonia application class.
/// </summary>
// ReSharper disable once PartialTypeWithSinglePart - Avalonia code generation
public partial class App : Application
{
    private static IBeaconLogger? _logger;

    /// <summary>
    ///     Loads the XAML resources of the application.
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    ///     Sets up the main window, the theme handler and cleanup work when the framework is ready.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (Design.IsDesignMode)
        {
            base.OnFrameworkInitializationCompleted();
            return;
        }

        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            throw new InvalidOperationException("The application had invalid lifetime.");

        var services = Program.Services;
        _logger = services.GetRequiredService<IBeaconLogger<App>>();
        var eventService = services.GetRequiredService<IEventService>();
        eventService.OnThemeChanged += ApplyTheme;

        desktop.MainWindow = services.GetRequiredService<StartupWindow>();
        desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;


#if DEBUG
        this.AttachDeveloperTools();
#endif

        var launcherStore = services.GetRequiredService<ILauncherStore>();
        desktop.ShutdownRequested += (_, _) =>
        {
            // Try deleting the temp directory on shutdown, but ignore any exceptions that may occur.
            try
            {
                FileSystemHelper.DeleteDirectory(launcherStore.GetTempDir());
            }
            catch (Exception)
            {
                // ignored
            }
        };

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    ///     Applies the specified theme to the application by setting the requested theme variant.
    /// </summary>
    /// <param name="theme">The theme to apply, either Light or Dark.</param>
    private void ApplyTheme(EThemeType theme)
    {
        Dispatcher.UIThread.Invoke(() =>
        {
            try
            {
                if (Current == null)
                    return;
                RequestedThemeVariant = theme switch
                {
                    EThemeType.Light => ThemeVariant.Light,
                    EThemeType.Dark => ThemeVariant.Dark,
                    _ => RequestedThemeVariant
                };
            }
            catch (Exception ex)
            {
                _logger?.LogCritical(ex, "Failed to apply theme");
            }
        });
    }
}
