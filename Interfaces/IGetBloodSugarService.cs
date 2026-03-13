using SharedModels;

namespace Interfaces;

public interface IGetBloodSugarService
{
    Task<string?> GetLatestGlucoseJsonAsync(CancellationToken cancellationToken = default);
}