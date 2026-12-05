using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DynamicData;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Binding;
using Tavstal.BeaconSDK.Helpers.IO;
using Tavstal.BeaconSDK.Helpers.Serialization;
using Tavstal.BeaconSDK.Models.Logging;
using Tavstal.BeaconSDK.Services.Abstractions;
using Tavstal.SaplingLauncher.Desktop.Helpers;
using Tavstal.SaplingLauncher.Desktop.Models.Avalonia;
using Tavstal.SaplingLauncher.Desktop.Models.Domain;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Serialization;
using Tavstal.SaplingLauncher.Desktop.Services.Localization;
using Tavstal.SaplingLauncher.Desktop.Services.Storage;
using Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;

namespace Tavstal.SaplingLauncher.Desktop.Views.Models.EditInstance;

/// <summary>
///     Handles the jar mods tab of the instance editor.
/// </summary>
public partial class EditInstanceViewModelJarMods : LauncherObservableObject
{
    private readonly IFilePickerService _filePickerService = null!;
    private readonly Func<string?> _getGameDirectory = () => null;
    private readonly InstanceModel _instance = null!;
    private readonly ITranslationService _translationService = null!;
    private readonly IBeaconLogger _logger = null!;

    private readonly SourceCache<ResourceBaseModel, string> _modsCache = new(x => x.Name);

    /// <summary>
    ///     Creates the view-model and sets up the jar mod filter.
    /// </summary>
    [RequiresUnreferencedCode(
        "Trimming may break this functionality if not configured to preserve the necessary members.")]
    public EditInstanceViewModelJarMods()
    {
        if (Design.IsDesignMode)
        {
            FilteredMods =
                new ReadOnlyObservableCollection<ResourceBaseModel>([]);
            return;
        }

        // Set up a reactive filter for the SearchQuery property.
        var filter = this.WhenAnyValue(x => x.SearchQuery)
            .Select(query =>
            {
                if (string.IsNullOrWhiteSpace(query))
                    return (Func<ResourceBaseModel, bool>)(_ => true); // No filter
                return (Func<ResourceBaseModel, bool>)(pack =>
                    pack.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
            });

        // Connect the cache to the reactive filter and bind results
        var subscription = _modsCache.Connect()
            .Filter(filter)
            .ObserveOnMainThread()
            .Bind(out var mods)
            .Subscribe();

        Disposables.Add(subscription);
        FilteredMods = mods;
    }

    /// <summary>
    ///     Creates the view-model for one instance.
    /// </summary>
    /// <param name="instance">The instance being edited.</param>
    /// <param name="getGameDirectory">Returns the game directory of the instance.</param>
    /// <param name="translationService">The service used to translate text.</param>
    /// <param name="filePickerService">The service used to choose mod files.</param>
    [RequiresUnreferencedCode(
        "Trimming may break this functionality if not configured to preserve the necessary members.")]
    public EditInstanceViewModelJarMods(InstanceModel instance, Func<string?> getGameDirectory, ITranslationService translationService,
        IFilePickerService filePickerService) : this()
    {
        _translationService = translationService;
        _instance = instance;
        _getGameDirectory = getGameDirectory;
        _logger = Program.Services.GetRequiredService<IBeaconLogger<EditInstanceViewModelMods>>();
        _filePickerService = filePickerService;
    }

    /// <summary>
    ///     Gets the jar mods that match the current search text.
    /// </summary>
    public ReadOnlyObservableCollection<ResourceBaseModel> FilteredMods { get; private set; }

    /// <summary>
    ///     Gets or sets the selected jar mod.
    /// </summary>
    [ObservableProperty]
    public partial ResourceBaseModel? SelectedMod { get; set; }

    /// <summary>
    ///     Gets or sets the text used to filter the jar mods.
    /// </summary>
    [ObservableProperty]
    public partial string? SearchQuery { get; set; } = string.Empty;

    /// <summary>
    ///     Clears the jar mod cache.
    /// </summary>
    /// <param name="disposing">True when the object is disposed by code.</param>
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _modsCache.Clear();
        _modsCache.Dispose();
        SelectedMod = null;
    }

    /// <summary>
    ///     Loads the jar mods of the instance.
    /// </summary>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>A task that completes when the jar mods are loaded.</returns>
    public async Task InitAsync(CancellationToken cancellationToken = default)
    {
        if (_instance.IsModded)
            return;
        await Dispatcher.UIThread.Invoke(async () => await RefreshModsAsync());
    }

    private void SaveMods()
    {
        _logger.LogDebug("Saving mods...");
        var gameDir = _getGameDirectory.Invoke();
        if (string.IsNullOrEmpty(gameDir))
            return;

        var modsDir = Path.Combine(gameDir, "jar-mods");
        if (!Directory.Exists(modsDir))
            return;

        var configFile = Path.Combine(modsDir, "config.json");
        Dictionary<string, bool> mods = [];

        foreach (var mod in _modsCache.Items)
        {
            if (mod.FilePath == null)
                continue;

            mods.Add(mod.FilePath, mod.IsEnabled);
        }

        JsonHelper.WriteJsonFile(configFile, mods, CommonJsonContext.Default.DictionaryStringBoolean);
    }

    private async Task RefreshModsAsync()
    {
        var gameDir = _getGameDirectory.Invoke();
        if (string.IsNullOrEmpty(gameDir))
            return;

        var modsDir = Path.Combine(gameDir, "jar-mods");
        Directory.CreateDirectory(modsDir);

        var configFile = Path.Combine(modsDir, "config.json");
        Dictionary<string, bool> mods = await JsonHelper.ReadJsonFileAsync(configFile, CommonJsonContext.Default.DictionaryStringBoolean) ?? [];

        _modsCache.Edit(innerCache =>
        {
            innerCache.Clear();

            foreach (var mod in mods)
                try
                {
                    var fileName = Path.GetFileName(mod.Key);
                    var size = new FileInfo(mod.Key).Length;

                    var newMod = new ResourceBaseModel
                    {
                        IsEnabled = mod.Value,
                        Name = fileName,
                        Icon = new BitmapEntry(null, null),
                        FileSize = size,
                        FilePath = mod.Key,
                        IsInstalled = true
                    };
                    innerCache.AddOrUpdate(newMod);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to load mod from {mod}:");
                }
        });
    }

    #region Commands

    [RelayCommand]
    private void Toggle(ResourceBaseModel mod)
    {
        mod.IsEnabled = !mod.IsEnabled;
        SaveMods();
    }

    [RelayCommand]
    private void MoveUp(ResourceBaseModel mod)
    {
        int index = _modsCache.Items.IndexOf(mod);
        if (index < 1)
            return;

        int newIndex = index - 1;
        List<ResourceBaseModel> newList = _modsCache.Items.ToList();
        newList.Remove(mod);
        newList.Insert(newIndex, mod);

        _modsCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(newList);
        });
        SaveMods();
    }

    [RelayCommand]
    private void MoveDown(ResourceBaseModel mod)
    {
        int index = _modsCache.Items.IndexOf(mod) + 1;
        if (index > _modsCache.Count - 1)
            return;

        int newIndex = index + 1;
        List<ResourceBaseModel> newList = _modsCache.Items.ToList();
        newList.Remove(mod);
        newList.Insert(newIndex, mod);

        _modsCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(newList);
        });
        SaveMods();
    }

    [RelayCommand]
    private void Remove(ResourceBaseModel mod)
    {
        if (!File.Exists(mod.FilePath))
            return;

        if (!FileSystemHelper.DeleteFile(mod.FilePath))
        {
            _logger.LogError("Failed to delete resource pack file: " + mod.FilePath);
            return;
        }

        _modsCache.Edit(innerCache =>
        {
            innerCache.Remove(mod);
        });

        SaveMods();
    }

    [RelayCommand]
    private async Task Add()
    {
        var result = await _filePickerService.OpenFilesPickerAsync(
            _translationService.Translate("common.select.files"),
            "MODS",
            [ "*.jar", "*.zip" ]
            );
        if (result == null || result.Count == 0)
            return;

        var gameDir = _getGameDirectory.Invoke();
        if (string.IsNullOrEmpty(gameDir))
            return;

        var modsDir = Path.Combine(gameDir, "jar-mods");
        Directory.CreateDirectory(modsDir);

        foreach (var mod in result)
        {
            if (!File.Exists(mod))
                continue;

            string fileName = Path.GetFileName(mod);
            string newPath = Path.Combine(modsDir, fileName);
            File.Copy(mod, newPath, true);

            _modsCache.Edit(innerCache =>
            {
                innerCache.AddOrUpdate(new ResourceBaseModel
                {
                    IsEnabled = true,
                    Name = fileName,
                    Icon = new BitmapEntry(null, null),
                    FileSize = new FileInfo(mod).Length,
                    FilePath = newPath,
                    IsInstalled = true
                });
            });
        }
        SaveMods();
    }

    [RelayCommand]
    private void OpenDirectory()
    {
        var gameDir = _getGameDirectory.Invoke();
        if (string.IsNullOrEmpty(gameDir))
            return;

        var modsDir = Path.Combine(gameDir, "jar-mods");
        Directory.CreateDirectory(modsDir);
        FileSystemHelper.OpenFolderInFileExplorer(modsDir);
    }

    #endregion
}
