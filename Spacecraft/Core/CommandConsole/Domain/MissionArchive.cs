namespace Spacecraft.Core.CommandConsole.Domain;

public class MissionArchive
{
    public DateTime SavedAtUtc { get; set; }
    public StationSnapshot Snapshot { get; set; } = null!;
    public List<SimulationCommandRecord> Commands { get; set; } = [];
    public List<StationEventRecord> Journal { get; set; } = [];
    public List<StationSnapshot> History { get; set; } = [];
}
