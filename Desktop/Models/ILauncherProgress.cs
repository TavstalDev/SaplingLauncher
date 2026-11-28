using Tavstal.BeaconSDK.Models;

namespace Tavstal.SaplingLauncher.Desktop.Models;

public interface ILauncherProgress : IProgressReporter
{
    void Report(string key);

    void Report(double progress, string key, params object[]? args);

    void OpenReporter() { }

    void CloseReporter() { }
}
