using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MeterCalibDesk.Data.Entities;

namespace MeterCalibDesk.Data.Repositories;

public interface IMeterRepository
{
    Task<IReadOnlyList<Meter>> ListAsync(CancellationToken ct = default);
    Task<Meter> AddAsync(Meter meter, CancellationToken ct = default);
    Task<CalibrationRun> StartCalibrationAsync(int meterId, CancellationToken ct = default);
    Task<CalibrationRun?> UpdateProgressAsync(int runId, double progress, CancellationToken ct = default);
    Task<CalibrationRun?> FinishCalibrationAsync(int runId, bool pass, CancellationToken ct = default);
}
