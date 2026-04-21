// Author Oxe

using Microsoft.Extensions.Logging;
using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service, null, null, typeof(StationJournalService))]
public sealed class StationSimulationService
{
    private readonly StationEvents                     _events  = null!;
    private readonly StationSimulationKernel           _kernel  = null!;
    private readonly StationStateRepository            _state   = null!;
    private readonly StationJournalRepository          _journal = null!;
    private readonly ILogger<StationSimulationService> _logger  = null!;

    private void Init()
    {
        PublishSnapshot(_state.GetCurrent());
    }

    public StationSnapshot GetCurrentSnapshot()
    {
        return _state.GetCurrent();
    }

    public IReadOnlyList<StationEventRecord> GetJournal()
    {
        return _journal.GetAll();
    }

    public StationSnapshot AdvanceOneTick()
    {
        var previous = _state.GetCurrent();
        var transition = _kernel.AdvanceOneTick(previous);
        var next = transition.Snapshot;

        _state.Save(next);
        PublishEvents(transition.Events);
        PublishSnapshot(next);
        _logger.LogInformation("Advanced simulation to tick {Tick}", next.Tick);
        return next.Clone();
    }

    public StationSnapshot Reset()
    {
        _journal.Reset();
        _state.Reset();
        var snapshot = _state.GetCurrent();
        PublishSnapshot(snapshot);
        return snapshot;
    }

    public StationSnapshot LoadSnapshot(StationSnapshot snapshot)
    {
        _state.Save(snapshot);
        PublishSnapshot(snapshot);
        return snapshot.Clone();
    }

    private void PublishSnapshot(StationSnapshot snapshot)
    {
        _events.SnapshotUpdated.OnEvent(snapshot.Clone());
    }

    private void PublishEvents(IEnumerable<IStationDomainEvent> events)
    {
        foreach (var domainEvent in events)
        {
            switch (domainEvent)
            {
                case PowerLowEvent evt:
                    _events.PowerLow.OnEvent(evt);
                    break;
                case LeakDetectedEvent evt:
                    _events.LeakDetected.OnEvent(evt);
                    break;
                case ModuleOfflineEvent evt:
                    _events.ModuleOffline.OnEvent(evt);
                    break;
                case RepairStartedEvent evt:
                    _events.RepairStarted.OnEvent(evt);
                    break;
                case ResearchCompletedEvent evt:
                    _events.ResearchCompleted.OnEvent(evt);
                    break;
                case CrewStressIncreasedEvent evt:
                    _events.CrewStressIncreased.OnEvent(evt);
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported domain event type '{domainEvent.GetType().Name}'.");
            }
        }
    }
}
