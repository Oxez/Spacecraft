namespace Spacecraft.Core.CommandConsole.Domain;

public class StationSubsystemSnapshot
{
    public required string Name { get; set; }
    public double Value { get; set; }
    public double Capacity { get; set; }
    public required string Unit { get; set; }
    public SubsystemHealth Health { get; set; }
    public required string Summary { get; set; }

    public StationSubsystemSnapshot Clone()
    {
        return new StationSubsystemSnapshot
        {
            Name = Name,
            Value = Value,
            Capacity = Capacity,
            Unit = Unit,
            Health = Health,
            Summary = Summary,
        };
    }
}
