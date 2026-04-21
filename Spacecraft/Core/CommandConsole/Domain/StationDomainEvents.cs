namespace Spacecraft.Core.CommandConsole.Domain;

public interface IStationDomainEvent
{
    int Tick { get; }
}

public sealed record PowerLowEvent(int Tick, double PowerPercent) : IStationDomainEvent;
public sealed record LeakDetectedEvent(int Tick, string ModuleName, double OxygenPercent) : IStationDomainEvent;
public sealed record ModuleOfflineEvent(int Tick, string ModuleName) : IStationDomainEvent;
public sealed record RepairStartedEvent(int Tick, string ModuleName) : IStationDomainEvent;
public sealed record ResearchCompletedEvent(int Tick, int CompletedProjects) : IStationDomainEvent;
public sealed record CrewStressIncreasedEvent(int Tick, double StressPercent) : IStationDomainEvent;
