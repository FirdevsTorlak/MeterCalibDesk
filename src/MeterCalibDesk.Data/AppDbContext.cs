using Microsoft.EntityFrameworkCore;
using MeterCalibDesk.Data.Entities;

namespace MeterCalibDesk.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Meter> Meters => Set<Meter>();
    public DbSet<CalibrationRun> CalibrationRuns => Set<CalibrationRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Meter>().HasKey(m => m.Id);
        modelBuilder.Entity<Meter>().Property(m => m.SerialNumber).IsRequired();
        modelBuilder.Entity<CalibrationRun>().HasKey(c => c.Id);
        modelBuilder.Entity<CalibrationRun>().Property(c => c.Progress).HasDefaultValue(0.0);
    }
}
