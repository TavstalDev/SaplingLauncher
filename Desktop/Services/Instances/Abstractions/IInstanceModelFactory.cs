using Tavstal.SaplingLauncher.Desktop.Models.Domain;
using Tavstal.SaplingLauncher.Desktop.Models.DTOs;

namespace Tavstal.SaplingLauncher.Desktop.Services.Instances.Abstractions;

/// <summary>
///     Creates <see cref="InstanceModel" /> objects from stored instance data.
/// </summary>
public interface IInstanceModelFactory
{
    /// <summary>
    ///     Creates a model for the given instance.
    /// </summary>
    /// <param name="instance">The instance data.</param>
    /// <returns>The new <see cref="InstanceModel" />.</returns>
    InstanceModel Create(Instance instance);
}
