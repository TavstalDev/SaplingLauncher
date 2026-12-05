using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Models.Domain;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Models.Enums;
using Tavstal.SaplingLauncher.Desktop.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Services.Content;
using Tavstal.SaplingLauncher.Desktop.Services.Content.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Instances;
using Tavstal.SaplingLauncher.Desktop.Services.Localization;
using Tavstal.SaplingLauncher.Desktop.Services.Presentation.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Views;
using Tavstal.SaplingLauncher.Desktop.Views.Dialogs;
using Tavstal.SaplingLauncher.Desktop.Views.Dialogs.Models;
using Tavstal.SaplingLauncher.Desktop.Views.Models;

namespace Tavstal.SaplingLauncher.Desktop.Services.Presentation;

/// <inheritdoc cref="IWindowFactory" />
public class WindowFactory : IWindowFactory
{
    private readonly IServiceProvider _services;

    /// <summary>
    ///     Initializes a new instance of the <see cref="WindowFactory" /> class.
    /// </summary>
    /// <param name="services">Service provider used to resolve windows and view models.</param>
    public WindowFactory(IServiceProvider services)
    {
        _services = services;
    }

    /// <inheritdoc />
    public MainWindow CreateMainWindow()
    {
        return _services.GetRequiredService<MainWindow>();
    }

    /// <inheritdoc />
    public CreateInstanceWindow CreateCreateInstanceWindow()
    {
        return _services.GetRequiredService<CreateInstanceWindow>();
    }

    /// <inheritdoc />
    public AccountsWindow CreateAccountsWindow()
    {
        return _services.GetRequiredService<AccountsWindow>();
    }

    /// <inheritdoc />
    public JavaSelectorWindow CreateJavaSelectorWindow()
    {
        return _services.GetRequiredService<JavaSelectorWindow>();
    }

    /// <inheritdoc />
    public IconSelectorWindow CreateIconSelectorWindow()
    {
        return _services.GetRequiredService<IconSelectorWindow>();
    }

    /// <inheritdoc />
    public ProgressWindow CreateProgressWindow(CancellationTokenSource? cancellationTokenSource = null)
    {
        return new ProgressWindow(_services.GetRequiredService<ITranslationService>(),
            _services.GetRequiredService<IBitmapService>(),
            cancellationTokenSource);
    }

    /// <inheritdoc />
    public EditInstanceWindow CreateEditInstanceWindow(InstanceModel instance)
    {
        var viewModel = new EditInstanceViewModel(instance,
            _services.GetRequiredService<IBeaconLogger<EditInstanceViewModel>>(),
            _services.GetRequiredService<ILauncherStore>(),
            _services.GetRequiredService<IEventService>(),
            _services.GetRequiredService<IBitmapService>(),
            _services.GetRequiredService<ITranslationService>(),
            _services.GetRequiredService<IEncryptionService>(),
            _services.GetRequiredService<IScreenService>(),
            _services.GetRequiredService<IDialogService>(),
            _services.GetRequiredService<IFilePickerService>());

        return new EditInstanceWindow(viewModel,
            _services.GetRequiredService<IEventService>(),
            _services.GetRequiredService<IDiscordPresenceService>(),
            _services.GetRequiredService<IBitmapService>());
    }

    /// <inheritdoc />
    public InstanceLogsWindow CreateInstanceLogsWindow(string instanceId)
    {
        var viewModel = new InstanceLogsViewModel(instanceId,
            _services.GetRequiredService<IBeaconLogger<InstanceLogsViewModel>>(),
            _services.GetRequiredService<ILauncherStore>(),
            _services.GetRequiredService<IEventService>(),
            _services.GetRequiredService<IFilePickerService>());

        return new InstanceLogsWindow(viewModel, _services.GetRequiredService<IBitmapService>());
    }

    /// <inheritdoc />
    public ExportWindow CreateExportWindow(Instance instance, EInstanceProvider provider)
    {
        var viewModel = new ExportViewModel(instance, provider,
            _services.GetRequiredService<ITranslationService>(),
            _services.GetRequiredService<ModrinthPackageService>(),
            _services.GetRequiredService<CurseForgePackageService>(),
            _services.GetRequiredService<IDialogService>(),
            _services.GetRequiredService<IFilePickerService>());

        return new ExportWindow(viewModel, _services.GetRequiredService<IBitmapService>());
    }

    /// <inheritdoc />
    public InstanceVersionSelectorWindow CreateInstanceVersionSelectorWindow(Instance instance)
    {
        var viewModel = new InstanceVersionSelectorViewModel(instance,
            _services.GetRequiredService<IBeaconLogger<InstanceVersionSelectorViewModel>>(),
            _services.GetRequiredService<ILauncherStore>(),
            _services.GetRequiredService<IManifestService>(),
            _services.GetRequiredService<IEventService>());

        return new InstanceVersionSelectorWindow(viewModel, _services.GetRequiredService<IBitmapService>());
    }

    /// <inheritdoc />
    public ResourceDownloadWindow CreateResourceDownloadWindow(Instance instance, EResourceType resourceType)
    {
        var viewModel = new ResourceDownloadViewModel(instance, resourceType,
            _services.GetRequiredService<IBeaconLogger<ResourceDownloadViewModel>>(),
            _services.GetRequiredService<ITranslationService>(),
            _services.GetRequiredService<ILauncherStore>(),
            _services.GetRequiredService<IManifestService>(),
            _services.GetRequiredService<IMetaCacheService>(),
            _services.GetRequiredService<IBitmapService>(),
            _services.GetRequiredService<IDialogService>());

        return new ResourceDownloadWindow(viewModel, _services.GetRequiredService<IBitmapService>());
    }

    /// <inheritdoc />
    public ResourceReviewWindow CreateResourceReviewWindow(Instance instance, EResourceType resourceType,
        List<ResourceDownloadModel> resources)
    {
        return new ResourceReviewWindow(instance, resourceType, resources,
            _services.GetRequiredService<IHttpService>(),
            _services.GetRequiredService<ITranslationService>(),
            _services.GetRequiredService<ILauncherStore>(),
            _services.GetRequiredService<IMetaCacheService>(),
            this,
            _services.GetRequiredService<IDialogService>(),
            _services.GetRequiredService<IBitmapService>());
    }
}
