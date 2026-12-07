using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Versioning;
using System.Threading;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ReactiveUI.Avalonia;
using Tavstal.BeaconSDK;
using Tavstal.BeaconSDK.Enums;
using Tavstal.BeaconSDK.Helpers.IO;
using Tavstal.BeaconSDK.Helpers.Platform;
using Tavstal.BeaconSDK.Helpers.Serialization;
using Tavstal.BeaconSDK.Models.Config;
using Tavstal.SaplingLauncher.Desktop.Models.Config;
using Tavstal.SaplingLauncher.Desktop.Serialization;
using Tavstal.SaplingLauncher.Desktop.Services;
using Tavstal.SaplingLauncher.Desktop.Services.Accounts;
using Tavstal.SaplingLauncher.Desktop.Services.Content;
using Tavstal.SaplingLauncher.Desktop.Services.Content.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Instances;
using Tavstal.SaplingLauncher.Desktop.Services.Instances.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Localization;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Startup;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Update;
using Tavstal.SaplingLauncher.Desktop.Views;
using Tavstal.SaplingLauncher.Desktop.Views.Dialogs;
using Tavstal.SaplingLauncher.Desktop.Views.Dialogs.Models;
using Tavstal.SaplingLauncher.Desktop.Views.Models;
using Velopack;

namespace Tavstal.SaplingLauncher.Desktop;

/// <summary>
///     Starts the app and sets up its services.
/// </summary>
internal static class Program
{
    private const string MutexName = "Global\\SaplingLauncher_5C0F1C0A-2258-4DD5-B454-0ED8FFF9E5A8";
    private static Mutex? Mutex { get; set; }

    /// <summary>
    ///     Gets the service provider used by the application.
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    /// <summary>
    ///     Starts the application, sets up logging and services, and opens the main window.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    [STAThread]
    [SupportedOSPlatform("windows")]
    [SupportedOSPlatform("linux")]
    [SupportedOSPlatform("macos")]
    [RequiresDynamicCode("Calls Microsoft.Extensions.Hosting.Host.CreateApplicationBuilder()")]
    public static void Main(string[] args)
    {
        // Prevent multiple instances of the application from running simultaneously
        Mutex = new Mutex(initiallyOwned: true, MutexName, out bool isNewInstance);
        if (!isNewInstance)
            return;

        VelopackApp.Build().Run();

        var appDir = GetApplicationDir();
        Directory.CreateDirectory(appDir);
        var keysDir = Path.Combine(appDir, ".keys");
        Directory.CreateDirectory(keysDir);

        string workDir = Directory.GetCurrentDirectory();
        var logsDir = Path.Combine(workDir, "logs");
        Directory.CreateDirectory(logsDir);
        var latestLog = Path.Combine(logsDir, "latest.log");

        var fileInfo = new FileInfo(latestLog);
        if (fileInfo.Exists)
        {
            var newPath = Path.Combine(logsDir, $"{fileInfo.LastWriteTime:yyyy-MM-dd_HH-mm-ss}.log");
            var archivePath = newPath + ".gz";
            File.Move(latestLog, newPath, true);
            FileSystemHelper.CompressFile(newPath, archivePath);
        }

        string fallbackKeys = Path.Combine(keysDir, "fallback");
        KeysData keysData;
        if (!File.Exists(fallbackKeys))
        {
            keysData = new KeysData();
            if (!JsonHelper.WriteJsonFile(fallbackKeys, keysData, CommonJsonContext.Default.KeysData))
            {
                Console.WriteLine("Failed to write keys file. Exiting...");
                return;
            }
        }
        else
        {
            var localKeysData = JsonHelper.ReadJsonFile(keysDir, CommonJsonContext.Default.KeysData);
            if (localKeysData == null)
            {
                localKeysData = new KeysData();
                if (!JsonHelper.WriteJsonFile(fallbackKeys, localKeysData, CommonJsonContext.Default.KeysData))
                {
                    Console.WriteLine("Failed to read & write keys file. Exiting...");
                    return;
                }
            }

            keysData = localKeysData;
        }

        var beaconConfig = new BeaconConfiguration
        {
            Auth = new AuthConfiguration { MicrosoftClientId = "496a0c42-aa74-41fe-b7bc-0ad155cdaa26" },
            DataProtection = new DataProtectionConfig
            {
                ApplicationName = "SaplingLauncher",
                ProtectorPurpose = "SaplingLauncher.Encryption.v1",
                KeysDirectory = keysDir,
                WindowsEntropy = keysData.WindowsEntropy,
                LinuxKey = keysData.LinuxKey,
                MacKey = keysData.MacKey
            },
            Http = new HttpConfig { Agent = "SaplingLauncher/2.0.0 (+https://github.com/TavstalDev/SaplingLauncher)" },
            Logging = new LoggingConfig
            {
                EnableCustomLogger = true,
                DefaultLogFilePath = latestLog,
#if DEBUG
                LogLevel = LogLevel.Debug
#else
                LogLevel = LogLevel.Information
#endif
            }
        };

        using var appHost = Host.CreateDefaultBuilder(args)
            .ConfigureHostOptions(opt =>
            {
                opt.ShutdownTimeout = TimeSpan.FromSeconds(3);
            })
            .ConfigureServices(services =>
            {
                services.AddSingleton<IHostLifetime, NoopHostLifetime>();
                services.AddBeaconServices(beaconConfig);
                services.AddSingleton<IEventService, EventService>();
                services.AddSingleton<IUpdateService, UpdateService>();
                services.AddSingleton<ITopLevelProvider, TopLevelProvider>();
                services.AddSingleton<IWindowFactory, WindowFactory>();
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<IFilePickerService, FilePickerService>();

                services.AddSingleton<ISkinService, SkinService>();
                services.AddSingleton<ILauncherStore, LauncherStore>();
                services.AddSingleton<IScreenService, ScreenService>();
                services.AddSingleton<IInstanceModelFactory, InstanceModelFactory>();

                services.AddSingleton<ITranslationService, TranslationService>();
                services.AddHostedService(sp => (TranslationService)sp.GetRequiredService<ITranslationService>());

                services.AddSingleton<IDiscordPresenceService, DiscordPresenceService>();

                services.AddSingleton<IValidationService, ValidationService>();
                services.AddSingleton<IModrinthApiClient, ModrinthApiClient>();
                services.AddSingleton<ModrinthPackageService, ModrinthPackageService>();
                services.AddSingleton<CurseForgePackageService, CurseForgePackageService>();
                services.AddSingleton<IBitmapService, BitmapService>();
                services.AddHostedService(sp => (BitmapService)sp.GetRequiredService<IBitmapService>());
                services.AddSingleton<IMetaCacheService, MetaCacheService>();
                services.AddHostedService(sp => (MetaCacheService)sp.GetRequiredService<IMetaCacheService>());

                // Startup window
                services.AddTransient<StartupViewModel>();
                services.AddTransient<StartupWindow>();
                // Main window
                services.AddTransient<MainViewModel>();
                services.AddTransient<MainWindow>();
                // Create Instance Window
                services.AddTransient<CreateInstanceViewModel>();
                services.AddTransient<CreateInstanceWindow>();
                // Accounts Window
                services.AddTransient<AccountsViewModel>();
                services.AddTransient<AccountsWindow>();
                // Java Selector Window
                services.AddTransient<JavaSelectorViewModel>();
                services.AddTransient<JavaSelectorWindow>();
                // Icon Selector Window
                services.AddTransient<IconSelectorViewModel>();
                services.AddTransient<IconSelectorWindow>();
            })
            .Build();
        Services = appHost.Services;

        try
        {
            appHost.Start();
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            appHost.StopAsync().GetAwaiter().GetResult();
            Mutex.ReleaseMutex();
            Mutex.Dispose();
        }
    }

    /// <summary>
    ///     Gets the folder where the app keeps its files.
    /// </summary>
    /// <returns>The path of the application folder.</returns>
    public static string GetApplicationDir()
    {
        switch (OsHelper.GetOperatingSystem())
        {
            case EOperatingSystem.WINDOWS:
            {
                string appDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(appDir, ".saplingLauncher");
            }
            case EOperatingSystem.LINUX:
            {
                string homeDir = OsHelper.GetHomeDirectory();
                return Path.Combine(homeDir, ".local", "share", ".saplingLauncher");
            }
            case EOperatingSystem.MACOS:
            {
                string homeDir = OsHelper.GetHomeDirectory();
                return Path.Combine(homeDir, "Library", "Application Support", "saplingLauncher");
            }
            case EOperatingSystem.UNKNOWN:
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    /// <summary>
    ///     Creates the Avalonia app builder used to start the UI. Also used by the visual designer.
    /// </summary>
    /// <returns>A configured <see cref="AppBuilder" />.</returns>
    private static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
#if DEBUG
            .LogToTrace()
#else
            .LogToTrace(Avalonia.Logging.LogEventLevel.Warning)
#endif
            .UseReactiveUI(_ => { });
    }

    #region Versioning

    /// <summary>
    ///     Gets the application version.
    /// </summary>
    public static string Version
    {
        get
        {
            if (!string.IsNullOrEmpty(field))
                return field;

            Version? currentVersion = null;
            try
            {
                var versionAttributes = Assembly.GetExecutingAssembly()
                    .GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
                if (versionAttributes.Length > 0)
                {
                    var informationalVersionAttribute =
                        (AssemblyInformationalVersionAttribute)versionAttributes[0];
                    if (informationalVersionAttribute.InformationalVersion.Contains("+"))
                    {
                        string[] parts = informationalVersionAttribute.InformationalVersion.Split('+', 2);
                        field = parts[0] +  "+" + (parts[1].Length > 8 ? parts[1].Substring(0, 8) : parts[1]);
                    }
                    else
                        field = informationalVersionAttribute.InformationalVersion;
                    return field;
                }
                else
                {
                    currentVersion = Assembly.GetExecutingAssembly().GetName().Version;
                }
            }
            catch
            {
                /* ignored */
            }

            field = currentVersion?.ToString() ?? "2.0.0";
            return field;
        }
    } = string.Empty;

    /// <summary>
    ///     Gets the name of the current build branch.
    /// </summary>
    public static string Branch
    {
        get
        {
            var configuration = Assembly.GetExecutingAssembly()
                .GetCustomAttribute<AssemblyConfigurationAttribute>()?
                .Configuration;

            return configuration?.ToLowerInvariant() switch
            {
                "debug" => "dev",
                "snapshot" => "snapshot",
                "release" => "stable",
                _ => "unknown"
            };
        }
    }

    private static string _buidDate = string.Empty;

    /// <summary>
    ///     Gets the build date of the application.
    /// </summary>
    public static string BuildDate
    {
        get
        {
            if (!string.IsNullOrEmpty(_buidDate))
                return _buidDate;

            var buildDateAttributes = Assembly.GetExecutingAssembly()
                .GetCustomAttributes(typeof(AssemblyMetadataAttribute), false);
            foreach (var attribute in buildDateAttributes)
                if (attribute is AssemblyMetadataAttribute { Key: "BuildDate" } metadata)
                {
                    _buidDate = metadata.Value ?? DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    return _buidDate;
                }

            _buidDate = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return _buidDate;
        }
    }

    #endregion
}
