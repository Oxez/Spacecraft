namespace Spacecraft.Core.CommandConsole.Domain;

public class SimulationCommandRecord
{
    public int Sequence { get; set; }
    public SimulationCommandType Type { get; set; }
    public int TickBefore { get; set; }
    public StationSnapshot? SnapshotPayload { get; set; }

    public SimulationCommandRecord Clone()
    {
        return new SimulationCommandRecord
        {
            Sequence = Sequence,
            Type = Type,
            TickBefore = TickBefore,
            SnapshotPayload = SnapshotPayload?.Clone(),
        };
    }
}
