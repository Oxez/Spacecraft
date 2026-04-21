namespace Spacecraft.Core.CommandConsole.Domain;

public class AlarmSnapshot
{
    public required string Code { get; set; }
    public required string Title { get; set; }
    public required string Message { get; set; }
    public AlarmSeverity Severity { get; set; }
    public int RaisedAtTick { get; set; }

    public AlarmSnapshot Clone()
    {
        return new AlarmSnapshot
        {
            Code = Code,
            Title = Title,
            Message = Message,
            Severity = Severity,
            RaisedAtTick = RaisedAtTick,
        };
    }
}
