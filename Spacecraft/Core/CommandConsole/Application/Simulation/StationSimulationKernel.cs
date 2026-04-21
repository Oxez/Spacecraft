// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationSimulationKernel
{
    public StationTransitionResult AdvanceOneTick(StationSnapshot previous)
    {
        var next = previous.Clone();
        next.Tick++;
        var events = new List<IStationDomainEvent>();

        UpdateModules(next, previous, events);
        UpdateRepairs(next, events);
        UpdatePower(next);
        UpdateOxygen(next);
        UpdateCrew(next, previous, events);
        UpdateLogistics(next);
        UpdateResearch(next, events);
        next.ActiveAlarms = BuildAlarms(next);
        PublishThresholdEvents(previous, next, events);

        return new StationTransitionResult
        {
            Snapshot = next,
            Events = events,
        };
    }

    private static void PublishThresholdEvents(StationSnapshot previous, StationSnapshot next, ICollection<IStationDomainEvent> events)
    {
        if (previous.Power.Value >= 32 && next.Power.Value < 32)
            events.Add(new PowerLowEvent(next.Tick, next.Power.Value));

        if (previous.Crew.Value < 65 && next.Crew.Value >= 65)
            events.Add(new CrewStressIncreasedEvent(next.Tick, next.Crew.Value));
    }

    private static void UpdateModules(StationSnapshot next, StationSnapshot previous, ICollection<IStationDomainEvent> events)
    {
        for (var index = 0; index < next.Modules.Count; index++)
        {
            var module = next.Modules[index];
            var previousModule = previous.Modules[index];

            var wear = 0.8 + ((next.Tick + (index * 3)) % 5) * 0.55;
            if (module.IsUnderRepair)
                wear = -7.5;

            module.Integrity = Clamp(module.Integrity - wear, 0, 100);
            module.Health = GetHealthFromIntegrity(module.Integrity);
            module.Summary = BuildModuleSummary(module);

            if (previousModule.Health != SubsystemHealth.Offline && module.Health == SubsystemHealth.Offline)
                events.Add(new ModuleOfflineEvent(next.Tick, module.Name));

            if (module.Name == "Habitat Ring" && previousModule.Integrity >= 58 && module.Integrity < 58)
                events.Add(new LeakDetectedEvent(next.Tick, module.Name, next.Oxygen.Value));
        }
    }

    private static void UpdateRepairs(StationSnapshot snapshot, ICollection<IStationDomainEvent> events)
    {
        var activeRepair = snapshot.Modules.FirstOrDefault(module => module.IsUnderRepair && module.Integrity >= 86);
        if (activeRepair != null)
            activeRepair.IsUnderRepair = false;

        var candidate = snapshot.Modules
            .Where(module => !module.IsUnderRepair && module.Health is SubsystemHealth.Critical or SubsystemHealth.Offline)
            .OrderBy(module => module.Integrity)
            .FirstOrDefault();

        if (candidate != null)
        {
            candidate.IsUnderRepair = true;
            events.Add(new RepairStartedEvent(snapshot.Tick, candidate.Name));
        }

        snapshot.Repairs.Value = snapshot.Modules.Count(module => module.IsUnderRepair);
        snapshot.Repairs.Health = snapshot.Repairs.Value switch
        {
            0 => SubsystemHealth.Nominal,
            <= 2 => SubsystemHealth.Warning,
            _ => SubsystemHealth.Critical,
        };
        snapshot.Repairs.Summary = snapshot.Repairs.Value == 0
            ? "Repair crews on standby"
            : $"{snapshot.Repairs.Value:0} crews active";
    }

    private static void UpdatePower(StationSnapshot snapshot)
    {
        var offlineModules = snapshot.Modules.Count(module => module.Health == SubsystemHealth.Offline);
        var repairLoad = snapshot.Modules.Count(module => module.IsUnderRepair);
        var drain = 1.8 + ((snapshot.Tick % 4) * 0.55) + (offlineModules * 1.2) + (repairLoad * 0.6);
        snapshot.Power.Value = Clamp(snapshot.Power.Value - drain, 0, 100);
        snapshot.Power.Health = GetHealthFromReserve(snapshot.Power.Value);
        snapshot.Power.Summary = snapshot.Power.Health switch
        {
            SubsystemHealth.Nominal => "Reactor output stable",
            SubsystemHealth.Warning => "Load shedding initiated",
            SubsystemHealth.Critical => "Battery reserve collapsing",
            _ => "Reactor buses offline",
        };
    }

    private static void UpdateOxygen(StationSnapshot snapshot)
    {
        var habitat = snapshot.Modules.First(module => module.Name == "Habitat Ring");
        var leakPenalty = habitat.Integrity < 58 ? 1.4 : 0;
        var powerPenalty = snapshot.Power.Value < 35 ? 0.9 : 0;
        snapshot.Oxygen.Value = Clamp(snapshot.Oxygen.Value - 0.9 - leakPenalty - powerPenalty, 0, 100);
        snapshot.Oxygen.Health = GetHealthFromReserve(snapshot.Oxygen.Value);
        snapshot.Oxygen.Summary = snapshot.Oxygen.Health switch
        {
            SubsystemHealth.Nominal => "Atmosphere recycled",
            SubsystemHealth.Warning => "Scrubbers compensating",
            SubsystemHealth.Critical => "Life support reserve thin",
            _ => "Oxygen generation halted",
        };
    }

    private static void UpdateCrew(StationSnapshot snapshot, StationSnapshot previous, ICollection<IStationDomainEvent> events)
    {
        var stressDelta = 0.7;
        if (snapshot.Power.Health is SubsystemHealth.Warning or SubsystemHealth.Critical)
            stressDelta += 1.2;
        if (snapshot.Oxygen.Health is SubsystemHealth.Warning or SubsystemHealth.Critical)
            stressDelta += 1.5;
        stressDelta += snapshot.Modules.Count(module => module.Health == SubsystemHealth.Offline) * 0.8;
        if (previous.Research.Value > snapshot.Research.Value)
            stressDelta -= 1.6;

        snapshot.Crew.Value = Clamp(snapshot.Crew.Value + stressDelta, 0, 100);
        snapshot.Crew.Health = snapshot.Crew.Value switch
        {
            < 45 => SubsystemHealth.Nominal,
            < 65 => SubsystemHealth.Warning,
            < 85 => SubsystemHealth.Critical,
            _ => SubsystemHealth.Offline,
        };
        snapshot.Crew.Summary = snapshot.Crew.Health switch
        {
            SubsystemHealth.Nominal => "Crew morale within tolerance",
            SubsystemHealth.Warning => "Fatigue climbing across shifts",
            SubsystemHealth.Critical => "Psych load near redline",
            _ => "Command discipline breaking down",
        };
    }

    private static void UpdateLogistics(StationSnapshot snapshot)
    {
        var backlogDelta = 1 + (snapshot.Tick % 2);
        backlogDelta += snapshot.Modules.Count(module => module.Health == SubsystemHealth.Offline);
        backlogDelta -= snapshot.Modules.Count(module => module.IsUnderRepair);
        snapshot.Logistics.Value = Clamp(snapshot.Logistics.Value + backlogDelta, 0, 100);
        snapshot.Logistics.Health = snapshot.Logistics.Value switch
        {
            < 35 => SubsystemHealth.Nominal,
            < 60 => SubsystemHealth.Warning,
            < 85 => SubsystemHealth.Critical,
            _ => SubsystemHealth.Offline,
        };
        snapshot.Logistics.Summary = snapshot.Logistics.Health switch
        {
            SubsystemHealth.Nominal => "Supply lanes flowing",
            SubsystemHealth.Warning => "Cargo routing congested",
            SubsystemHealth.Critical => "Backlog choking operations",
            _ => "Dock traffic gridlocked",
        };
    }

    private static void UpdateResearch(StationSnapshot snapshot, ICollection<IStationDomainEvent> events)
    {
        var throughput = 6.5;
        if (snapshot.Power.Health == SubsystemHealth.Warning)
            throughput -= 2.2;
        if (snapshot.Power.Health is SubsystemHealth.Critical or SubsystemHealth.Offline)
            throughput -= 4.1;
        throughput -= snapshot.Modules.Count(module => module.Health == SubsystemHealth.Offline && module.Name == "Research Lab") * 3.0;
        throughput = Math.Max(1.5, throughput);

        snapshot.Research.Value = Clamp(snapshot.Research.Value + throughput, 0, 120);
        if (snapshot.Research.Value >= 100)
        {
            snapshot.Research.Value -= 100;
            snapshot.CompletedResearchProjects++;
            events.Add(new ResearchCompletedEvent(snapshot.Tick, snapshot.CompletedResearchProjects));
        }

        snapshot.Research.Health = snapshot.Research.Value switch
        {
            < 34 => SubsystemHealth.Warning,
            < 80 => SubsystemHealth.Nominal,
            _ => SubsystemHealth.Warning,
        };
        snapshot.Research.Summary = $"Project queue {snapshot.CompletedResearchProjects:00} complete";
    }

    private static List<AlarmSnapshot> BuildAlarms(StationSnapshot snapshot)
    {
        var alarms = new List<AlarmSnapshot>();

        if (snapshot.Power.Value < 32)
        {
            alarms.Add(new AlarmSnapshot
            {
                Code = "PWR-LOW",
                Title = "Power Reserve Low",
                Message = "Battery reserve below tactical threshold.",
                Severity = AlarmSeverity.Warning,
                RaisedAtTick = snapshot.Tick,
            });
        }

        if (snapshot.Oxygen.Value < 52)
        {
            alarms.Add(new AlarmSnapshot
            {
                Code = "OXY-LEAK",
                Title = "Atmosphere Integrity Risk",
                Message = "Oxygen recycle rate insufficient for current load.",
                Severity = AlarmSeverity.Critical,
                RaisedAtTick = snapshot.Tick,
            });
        }

        foreach (var module in snapshot.Modules.Where(module => module.Health == SubsystemHealth.Offline))
        {
            alarms.Add(new AlarmSnapshot
            {
                Code = "MOD-OFF",
                Title = $"{module.Name} Offline",
                Message = "Subsystem no longer responding to command bus.",
                Severity = AlarmSeverity.Critical,
                RaisedAtTick = snapshot.Tick,
            });
        }

        if (snapshot.Crew.Value >= 65)
        {
            alarms.Add(new AlarmSnapshot
            {
                Code = "CREW-STRESS",
                Title = "Crew Stress Elevated",
                Message = "Psychological load requires schedule relief.",
                Severity = AlarmSeverity.Warning,
                RaisedAtTick = snapshot.Tick,
            });
        }

        return alarms;
    }

    private static SubsystemHealth GetHealthFromReserve(double value)
    {
        return value switch
        {
            >= 60 => SubsystemHealth.Nominal,
            >= 35 => SubsystemHealth.Warning,
            > 0 => SubsystemHealth.Critical,
            _ => SubsystemHealth.Offline,
        };
    }

    private static SubsystemHealth GetHealthFromIntegrity(double value)
    {
        return value switch
        {
            >= 75 => SubsystemHealth.Nominal,
            >= 45 => SubsystemHealth.Warning,
            >= 15 => SubsystemHealth.Critical,
            _ => SubsystemHealth.Offline,
        };
    }

    private static string BuildModuleSummary(StationModuleSnapshot module)
    {
        if (module.IsUnderRepair)
            return "Repair drones engaged";

        return module.Health switch
        {
            SubsystemHealth.Nominal => "Nominal response envelope",
            SubsystemHealth.Warning => "Performance drift observed",
            SubsystemHealth.Critical => "Stability window narrowing",
            _ => "No response from module bus",
        };
    }

    private static double Clamp(double value, double min, double max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
}
