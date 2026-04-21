// Author Oxe

using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Core.CommandConsole.Domain;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class SaveStationSnapshotUseCase
{
    private readonly StationSimulationService           _simulation  = null!;
    private readonly StationSnapshotPersistenceService  _persistence = null!;
    private readonly SimulationCommandJournalRepository _commands    = null!;
    private readonly StationJournalRepository           _journal     = null!;
    private readonly StationTelemetryHistoryRepository  _history     = null!;

    public string Execute()
    {
        var snapshot = _simulation.GetCurrentSnapshot();
        var archive = new MissionArchive
        {
            SavedAtUtc = DateTime.UtcNow,
            Snapshot = snapshot.Clone(),
            Commands = _commands.GetAll().Select(command => command.Clone()).ToList(),
            Journal = _journal.GetAll().Select(entry => new StationEventRecord
            {
                Sequence = entry.Sequence,
                Code = entry.Code,
                Title = entry.Title,
                Message = entry.Message,
                Category = entry.Category,
                Severity = entry.Severity,
                Tick = entry.Tick,
                TickLabel = entry.TickLabel
            }).ToList(),
            History = _history.GetRecent().Select(item => item.Clone()).ToList(),
        };

        _persistence.Save(snapshot);
        return _persistence.SaveArchive(archive);
    }
}
