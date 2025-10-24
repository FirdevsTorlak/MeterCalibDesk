namespace MeterCalibDesk.Data.Entities;

public class Meter
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Type { get; set; } = "Gas"; // Gas / Water / Heat
    public string Status { get; set; } = "Idle"; // Idle / Calibrating / Error
}
