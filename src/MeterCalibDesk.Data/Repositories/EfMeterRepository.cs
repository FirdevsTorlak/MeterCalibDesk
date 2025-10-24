using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MeterCalibDesk.Data.Entities;

namespace MeterCalibDesk.Data.Repositories;

public class EfMeterRepository : IMeterRepository
{
    private readonly AppDbContext _db;

    public EfMeterRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Meter>> ListAsync(CancellationToken ct = default)
        => await _db.Meters.AsNoTracking().OrderBy(m => m.SerialNumber).ToListAsync(ct);

    public async Task<Meter> AddAsync(Meter meter, CancellationToken ct = default)
    {
        _db.Meters.Add(meter);
        await _db.SaveChangesAsync(ct);
        return meter;
    }

    public async Task<CalibrationRun> StartCalibrationAsync(int meterId, CancellationToken ct = default)
    {
        var run = new CalibrationRun { MeterId = meterId, Progress = 0.0, Result = "Pending" };
        _db.CalibrationRuns.Add(run);
        var meter = await _db.Meters.FindAsync(new object[] { meterId }, ct);
        if (meter is not null) meter.Status = "Calibrating";
        await _db.SaveChangesAsync(ct);
        return run;
    }

    public async Task<CalibrationRun?> UpdateProgressAsync(int runId, double progress, CancellationToken ct = default)
    {
        var run = await _db.CalibrationRuns.FindAsync(new object[] { runId }, ct);
        if (run is null) return null;
        run.Progress = progress;
        await _db.SaveChangesAsync(ct);
        return run;
    }

    public async Task<CalibrationRun?> FinishCalibrationAsync(int runId, bool pass, CancellationToken ct = default)
    {
        var run = await _db.CalibrationRuns.FindAsync(new object[] { runId }, ct);
        if (run is null) return null;
        run.Result = pass ? "Pass" : "Fail";
        run.FinishedAt = System.DateTime.UtcNow;
        var meter = await _db.Meters.FindAsync(new object[] { run.MeterId }, ct);
        if (meter is not null) meter.Status = "Idle";
        await _db.SaveChangesAsync(ct);
        return run;
    }
}
