using Tavstal.BeaconSDK.Models;

namespace Tavstal.SaplingLauncher.Desktop.Models;

/// <summary>
///     Adds status messages and reporter window control to the SDK progress reporter.
/// </summary>
public interface ILauncherProgress : IProgressReporter
{
    /// <summary>
    ///     Shows a translated status message.
    /// </summary>
    /// <param name="key">The translation key of the message.</param>
    void Report(string key);

    /// <summary>
    ///     Shows progress with a translated status message.
    /// </summary>
    /// <param name="progress">The progress percentage, from 0 to 100.</param>
    /// <param name="key">The translation key of the message.</param>
    /// <param name="args">Values to insert into the translated text.</param>
    void Report(double progress, string key, params object[]? args);

    /// <summary>
    ///     Opens the progress window if it is not open yet.
    /// </summary>
    void OpenReporter() { }

    /// <summary>
    ///     Closes the progress window.
    /// </summary>
    void CloseReporter() { }
}
