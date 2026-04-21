// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class LoadStationSnapshotUseCase
{
    private readonly StationSimulationService           _simulation  = null!;
    private readonly StationSnapshotPersistenceService  _persistence = null!;
    private readonly SimulationCommandJournalRepository _commands    = null!;
    private readonly StationJournalRepository           _journal     = null!;
    private readonly StationTelemetryHistoryRepository  _history     = null!;

    public StationSnapshot? Execute()
    {
        var archive = _persistence.LoadArchive();
        if (archive == null)
            return null;

        _commands.ReplaceAll(archive.Commands);
        _journal.ReplaceAll(archive.Journal);
        _history.ReplaceAll(archive.History);

        return _simulation.LoadSnapshot(archive.Snapshot);
    }
}
