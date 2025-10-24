using System.Threading.Tasks;
using Xunit;
using MeterCalibDesk.Data.Repositories;
using MeterCalibDesk.Data.Entities;

namespace MeterCalibDesk.Tests;

public class InMemoryRepoTests
{
    [Fact]
    public async Task Add_And_Calibrate_Meter_Works()
    {
        var repo = new InMemoryMeterRepository();
        var meter = await repo.AddAsync(new Meter { SerialNumber = "TEST-1", Type = "Gas" });
        Assert.True(meter.Id > 0);

        var run = await repo.StartCalibrationAsync(meter.Id);
        Assert.NotNull(run);
        Assert.True(run.Id > 0);

        var updated = await repo.UpdateProgressAsync(run.Id, 50.0);
        Assert.NotNull(updated);
        Assert.Equal(50.0, updated!.Progress);

        var finished = await repo.FinishCalibrationAsync(run.Id, true);
        Assert.NotNull(finished);
        Assert.Equal("Pass", finished!.Result);
    }
}
