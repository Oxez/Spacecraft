namespace Spacecraft.Core.CommandConsole.Domain;

public class StationSnapshot
{
    public int Tick { get; set; }
    public int CompletedResearchProjects { get; set; }
    public StationSubsystemSnapshot Power { get; set; } = null!;
    public StationSubsystemSnapshot Oxygen { get; set; } = null!;
    public StationSubsystemSnapshot Crew { get; set; } = null!;
    public StationSubsystemSnapshot Logistics { get; set; } = null!;
    public StationSubsystemSnapshot Repairs { get; set; } = null!;
    public StationSubsystemSnapshot Research { get; set; } = null!;
    public List<StationModuleSnapshot> Modules { get; set; } = [];
    public List<AlarmSnapshot> ActiveAlarms { get; set; } = [];

    public StationSnapshot Clone()
    {
        return new StationSnapshot
        {
            Tick = Tick,
            CompletedResearchProjects = CompletedResearchProjects,
            Power = Power.Clone(),
            Oxygen = Oxygen.Clone(),
            Crew = Crew.Clone(),
            Logistics = Logistics.Clone(),
            Repairs = Repairs.Clone(),
            Research = Research.Clone(),
            Modules = Modules.Select(module => module.Clone()).ToList(),
            ActiveAlarms = ActiveAlarms.Select(alarm => alarm.Clone()).ToList(),
        };
    }

    public static StationSnapshot CreateDefault()
    {
        return new StationSnapshot
        {
            Tick = 0,
            CompletedResearchProjects = 0,
            Power = new StationSubsystemSnapshot
            {
                Name = "Power",
                Value = 92,
                Capacity = 100,
                Unit = "%",
                Health = SubsystemHealth.Nominal,
                Summary = "Reactor output stable",
            },
            Oxygen = new StationSubsystemSnapshot
            {
                Name = "Oxygen",
                Value = 96,
                Capacity = 100,
                Unit = "%",
                Health = SubsystemHealth.Nominal,
                Summary = "Atmosphere recycled",
            },
            Crew = new StationSubsystemSnapshot
            {
                Name = "Crew",
                Value = 18,
                Capacity = 100,
                Unit = "% stress",
                Health = SubsystemHealth.Nominal,
                Summary = "Crew morale within tolerance",
            },
            Logistics = new StationSubsystemSnapshot
            {
                Name = "Logistics",
                Value = 14,
                Capacity = 100,
                Unit = " backlog",
                Health = SubsystemHealth.Nominal,
                Summary = "Supply lanes flowing",
            },
            Repairs = new StationSubsystemSnapshot
            {
                Name = "Repairs",
                Value = 0,
                Capacity = 6,
                Unit = " teams",
                Health = SubsystemHealth.Nominal,
                Summary = "Repair crews on standby",
            },
            Research = new StationSubsystemSnapshot
            {
                Name = "Research",
                Value = 22,
                Capacity = 100,
                Unit = "%",
                Health = SubsystemHealth.Nominal,
                Summary = "Lab sequence in progress",
            },
            Modules =
            [
                new StationModuleSnapshot
                {
                    Name = "Reactor Core",
                    Integrity = 91,
                    CrewAssigned = 6,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Nominal,
                    Summary = "Output balanced"
                },
                new StationModuleSnapshot
                {
                    Name = "Habitat Ring",
                    Integrity = 84,
                    CrewAssigned = 14,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Nominal,
                    Summary = "Pressure steady"
                },
                new StationModuleSnapshot
                {
                    Name = "Hydroponics Bay",
                    Integrity = 79,
                    CrewAssigned = 4,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Warning,
                    Summary = "Nutrient pumps drifting"
                },
                new StationModuleSnapshot
                {
                    Name = "Docking Spine",
                    Integrity = 88,
                    CrewAssigned = 3,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Nominal,
                    Summary = "Berths available"
                },
                new StationModuleSnapshot
                {
                    Name = "Research Lab",
                    Integrity = 86,
                    CrewAssigned = 7,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Nominal,
                    Summary = "Prototype in validation"
                },
                new StationModuleSnapshot
                {
                    Name = "Comms Array",
                    Integrity = 83,
                    CrewAssigned = 2,
                    IsUnderRepair = false,
                    Health = SubsystemHealth.Nominal,
                    Summary = "Relay latency acceptable"
                },
            ],
        };
    }
}
