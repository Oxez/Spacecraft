namespace Spacecraft.Core.CommandConsole.Domain;

public class StationModuleSnapshot
{
    public required string Name { get; set; }
    public double Integrity { get; set; }
    public int CrewAssigned { get; set; }
    public bool IsUnderRepair { get; set; }
    public SubsystemHealth Health { get; set; }
    public required string Summary { get; set; }

    public StationModuleSnapshot Clone()
    {
        return new StationModuleSnapshot
        {
            Name = Name,
            Integrity = Integrity,
            CrewAssigned = CrewAssigned,
            IsUnderRepair = IsUnderRepair,
            Health = Health,
            Summary = Summary,
        };
    }
}
