using System.Threading;
using System.Threading.Tasks;

namespace Tavstal.SaplingLauncher.Desktop.Services.Update;

/// <summary>
///     Defines operations for checking and applying launcher updates.
/// </summary>
public interface IUpdateService
{
    /// <summary>
    ///     Checks whether the launcher runs in portable mode.
    /// </summary>
    /// <returns><see langword="true" /> when the launcher is portable; otherwise, <see langword="false" />.</returns>
    bool IsPortable();

    /// <summary>
    ///     Checks whether a new launcher update is available.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token observed during the check.</param>
    /// <returns>A task that resolves to <see langword="true" /> when an update is available.</returns>
    Task<bool> CheckAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Downloads and applies the available launcher update.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token observed during the update.</param>
    /// <returns>A task that resolves to <see langword="true" /> when the update was applied.</returns>
    Task<bool> ApplyAsync(CancellationToken cancellationToken = default);
}
