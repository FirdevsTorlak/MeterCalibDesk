using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MeterCalibDesk.Data.Entities;

namespace MeterCalibDesk.Data.Repositories;

public class InMemoryMeterRepository : IMeterRepository
{
    private readonly List<Meter> _meters = new();
    private readonly List<CalibrationRun> _runs = new();
    private int _nextMeterId = 1;
    private int _nextRunId = 1;

    public InMemoryMeterRepository()
    {
        AddAsync(new Meter { SerialNumber = "GAS-0001", Type = "Gas" }).Wait();
        AddAsync(new Meter { SerialNumber = "WAT-0001", Type = "Water" }).Wait();
        AddAsync(new Meter { SerialNumber = "HEAT-0001", Type = "Heat" }).Wait();
    }

    public Task<IReadOnlyList<Meter>> ListAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Meter>)_meters.OrderBy(m => m.SerialNumber).ToList());

    public Task<Meter> AddAsync(Meter meter, CancellationToken ct = default)
    {
        meter.Id = _nextMeterId++;
        _meters.Add(meter);
        return Task.FromResult(meter);
    }

    public Task<CalibrationRun> StartCalibrationAsync(int meterId, CancellationToken ct = default)
    {
        var meter = _meters.First(m => m.Id == meterId);
        meter.Status = "Calibrating";
        var run = new CalibrationRun { Id = _nextRunId++, MeterId = meterId, Progress = 0.0, Result = "Pending" };
        _runs.Add(run);
        return Task.FromResult(run);
    }

    public Task<CalibrationRun?> UpdateProgressAsync(int runId, double progress, CancellationToken ct = default)
    {
        var run = _runs.FirstOrDefault(r => r.Id == runId);
        if (run is null) return Task.FromResult<CalibrationRun?>(null);
        run.Progress = progress;
        return Task.FromResult<CalibrationRun?>(run);
    }

    public Task<CalibrationRun?> FinishCalibrationAsync(int runId, bool pass, CancellationToken ct = default)
    {
        var run = _runs.FirstOrDefault(r => r.Id == runId);
        if (run is null) return Task.FromResult<CalibrationRun?>(null);
        run.Result = pass ? "Pass" : "Fail";
        run.FinishedAt = System.DateTime.UtcNow;
        var meter = _meters.First(m => m.Id == run.MeterId);
        meter.Status = "Idle";
        return Task.FromResult<CalibrationRun?>(run);
    }
}
