using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tavstal.BeaconSDK.Models.Instance;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.Config;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs.Patch;

namespace Tavstal.SaplingLauncher.Desktop.Services.Storage.Abstractions;

/// <summary>
///     Defines storage operations for launcher settings, accounts, instances, and cached data.
/// </summary>
public interface ILauncherStore
{
    /// <summary>
    ///     Gets the directory used for temporary files.
    /// </summary>
    /// <returns>The path of the temporary directory.</returns>
    string GetTempDir();

    /// <summary>
    ///     Gets the launcher settings from memory.
    /// </summary>
    /// <returns>The cached settings, or <see langword="null" /> when they are not loaded.</returns>
    CoreConfig? GetSettings();

    /// <summary>
    ///     Gets launcher settings from disk, creating them if needed.
    /// </summary>
    /// <param name="screenResolution">Optional screen size used for new settings.</param>
    /// <param name="cancellationToken">Cancellation token observed while reading or writing settings.</param>
    /// <returns>A task that resolves to the launcher settings.</returns>
    Task<CoreConfig> GetSettingsAsync(Resolution? screenResolution = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves the launcher settings.
    /// </summary>
    /// <param name="settings">The settings to save.</param>
    /// <returns><see langword="true" /> when the settings were saved; otherwise, <see langword="false" />.</returns>
    bool SaveSettings(CoreConfig settings);

    /// <summary>
    ///     Saves the launcher settings asynchronously.
    /// </summary>
    /// <param name="settings">The settings to save.</param>
    /// <param name="cancellationToken">Cancellation token observed while saving.</param>
    /// <returns>A task that resolves to <see langword="true" /> when the settings were saved.</returns>
    Task<bool> SaveSettingsAsync(CoreConfig settings, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the account data from memory.
    /// </summary>
    /// <returns>The cached account data, or <see langword="null" /> when it is not loaded.</returns>
    AccountData? GetAccountData();

    /// <summary>
    ///     Gets account data from disk, creating it if needed.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token observed while reading or writing data.</param>
    /// <returns>A task that resolves to the account data.</returns>
    Task<AccountData> GetAccountDataAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves the account data.
    /// </summary>
    /// <param name="accountData">The account data to save.</param>
    /// <returns><see langword="true" /> when the data was saved; otherwise, <see langword="false" />.</returns>
    bool SaveAccountData(AccountData accountData);

    /// <summary>
    ///     Saves the account data asynchronously.
    /// </summary>
    /// <param name="accountData">The account data to save.</param>
    /// <param name="cancellationToken">Cancellation token observed while saving.</param>
    /// <returns>A task that resolves to <see langword="true" /> when the data was saved.</returns>
    Task<bool> SaveAccountDataAsync(AccountData accountData, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the instances from memory.
    /// </summary>
    /// <returns>The cached instances, or <see langword="null" /> when they are not loaded.</returns>
    List<Instance>? GetInstances();

    /// <summary>
    ///     Gets instances from disk, creating an empty list if needed.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token observed while reading or writing data.</param>
    /// <returns>A task that resolves to the list of instances.</returns>
    Task<List<Instance>> GetInstancesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves the list of instances.
    /// </summary>
    /// <param name="instances">The instances to save.</param>
    /// <returns><see langword="true" /> when the instances were saved; otherwise, <see langword="false" />.</returns>
    bool SaveInstances(List<Instance> instances);

    /// <summary>
    ///     Saves the list of instances asynchronously.
    /// </summary>
    /// <param name="instances">The instances to save.</param>
    /// <param name="cancellationToken">Cancellation token observed while saving.</param>
    /// <returns>A task that resolves to <see langword="true" /> when the instances were saved.</returns>
    Task<bool> SaveInstancesAsync(List<Instance> instances, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the resources of an instance.
    /// </summary>
    /// <param name="instance">The instance whose resources to read.</param>
    /// <returns>The stored resources, or <see langword="null" /> when they are not available.</returns>
    List<InstanceResource>? GetInstanceResources(Instance instance);

    /// <summary>
    ///     Gets the resources of an instance asynchronously.
    /// </summary>
    /// <param name="instance">The instance whose resources to read.</param>
    /// <param name="cancellationToken">Cancellation token observed while reading data.</param>
    /// <returns>A task that resolves to the list of resources.</returns>
    Task<List<InstanceResource>> GetInstanceResourcesAsync(Instance instance,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Saves the resources of an instance.
    /// </summary>
    /// <param name="instance">The instance that owns the resources.</param>
    /// <param name="resources">The resources to save.</param>
    /// <returns><see langword="true" /> when the resources were saved; otherwise, <see langword="false" />.</returns>
    bool SaveInstanceResources(Instance instance, List<InstanceResource> resources);

    /// <summary>
    ///     Saves the resources of an instance asynchronously.
    /// </summary>
    /// <param name="instance">The instance that owns the resources.</param>
    /// <param name="resources">The resources to save.</param>
    /// <param name="cancellationToken">Cancellation token observed while saving.</param>
    /// <returns>A task that resolves to <see langword="true" /> when the resources were saved.</returns>
    Task<bool> SaveInstanceResourcesAsync(Instance instance, List<InstanceResource> resources,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets the cached patch notes.
    /// </summary>
    /// <param name="cacheDir">The directory that holds the cache file.</param>
    /// <param name="cancellationToken">Cancellation token observed while reading the cache.</param>
    /// <returns>A task that resolves to the list of patch notes.</returns>
    Task<List<PatchNote>> GetPatchNotesAsync(string cacheDir, CancellationToken cancellationToken = default);
}
