// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class GetStationJournalUseCase
{
    private readonly StationSimulationService _simulation = null!;

    public IReadOnlyList<StationEventRecord> Execute()
    {
        return _simulation.GetJournal();
    }
}
