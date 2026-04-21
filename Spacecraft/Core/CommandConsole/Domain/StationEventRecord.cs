namespace Spacecraft.Core.CommandConsole.Domain;

public class StationEventRecord
{
    public int Sequence { get; set; }
    public required string Code { get; set; }
    public required string Title { get; set; }
    public required string Message { get; set; }
    public required string Category { get; set; }
    public AlarmSeverity Severity { get; set; }
    public int Tick { get; set; }
    public required string TickLabel { get; set; }
}
