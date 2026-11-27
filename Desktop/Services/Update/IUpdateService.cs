using System.Threading;
using System.Threading.Tasks;

namespace Tavstal.KonkordLauncher.Desktop.Services.Update;

public interface IUpdateService
{
    bool IsPortable();

    Task<bool> CheckAsync(CancellationToken cancellationToken = default);

    Task<bool> ApplyAsync(CancellationToken cancellationToken = default);
}
