// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Event;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Events)]
public sealed class StationEvents
{
    public readonly CoreEvent<PowerLowEvent>            PowerLow            = null!;
    public readonly CoreEvent<LeakDetectedEvent>        LeakDetected        = null!;
    public readonly CoreEvent<ModuleOfflineEvent>       ModuleOffline       = null!;
    public readonly CoreEvent<RepairStartedEvent>       RepairStarted       = null!;
    public readonly CoreEvent<ResearchCompletedEvent>   ResearchCompleted   = null!;
    public readonly CoreEvent<CrewStressIncreasedEvent> CrewStressIncreased = null!;
    public readonly CoreEvent<StationSnapshot>          SnapshotUpdated     = null!;
    public readonly CoreEvent<StationEventRecord>       JournalAppended     = null!;
}
