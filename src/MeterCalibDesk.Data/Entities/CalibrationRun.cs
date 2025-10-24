using System;

namespace MeterCalibDesk.Data.Entities;

public class CalibrationRun
{
    public int Id { get; set; }
    public int MeterId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
    public string Result { get; set; } = "Pending"; // Pending / Pass / Fail
    public double Progress { get; set; }
}
