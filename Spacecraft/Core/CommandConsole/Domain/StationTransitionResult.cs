namespace Spacecraft.Core.CommandConsole.Domain;

public class StationTransitionResult
{
    public required StationSnapshot Snapshot { get; init; }
    public required IReadOnlyList<IStationDomainEvent> Events { get; init; }
}
