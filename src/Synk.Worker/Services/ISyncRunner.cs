using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.AD.Jobs.Services;

public interface ISyncRunner
{
    Task RunOnceAsync(CancellationToken cancellationToken = default);
}
