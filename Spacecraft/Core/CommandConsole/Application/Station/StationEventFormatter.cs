// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationEventFormatter
{
    public StationEventRecord Format(IStationDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            PowerLowEvent evt => Create(evt.Tick, "PowerLow", "Power reserve low", $"Power dropped to {evt.PowerPercent:0.0}%.", AlarmSeverity.Warning),
            LeakDetectedEvent evt => Create(evt.Tick, "LeakDetected", "Atmospheric leak detected", $"{evt.ModuleName} compromised. Oxygen at {evt.OxygenPercent:0.0}%.", AlarmSeverity.Critical),
            ModuleOfflineEvent evt => Create(evt.Tick, "ModuleOffline", "Module offline", $"{evt.ModuleName} dropped offline.", AlarmSeverity.Critical),
            RepairStartedEvent evt => Create(evt.Tick, "RepairStarted", "Repair team dispatched", $"Repair crew redirected to {evt.ModuleName}.", AlarmSeverity.Advisory),
            ResearchCompletedEvent evt => Create(evt.Tick, "ResearchCompleted", "Research milestone complete", $"Completed project #{evt.CompletedProjects}.", AlarmSeverity.Advisory),
            CrewStressIncreasedEvent evt => Create(evt.Tick, "CrewStressIncreased", "Crew stress increased", $"Crew stress reached {evt.StressPercent:0.0}%.", AlarmSeverity.Warning),
            _ => throw new InvalidOperationException($"Unsupported domain event type '{domainEvent.GetType().Name}'.")
        };
    }

    private static StationEventRecord Create(int tick, string code, string title, string message, AlarmSeverity severity)
    {
        return new StationEventRecord
        {
            Sequence = 0,
            Code = code,
            Title = title,
            Message = message,
            Category = "Simulation",
            Severity = severity,
            Tick = tick,
            TickLabel = $"T+{tick:0000}",
        };
    }
}
