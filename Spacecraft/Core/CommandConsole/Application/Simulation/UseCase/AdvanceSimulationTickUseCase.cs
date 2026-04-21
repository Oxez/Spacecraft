// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class AdvanceSimulationTickUseCase
{
    private readonly StationSimulationService           _simulation = null!;
    private readonly SimulationCommandJournalRepository _commands   = null!;

    public StationSnapshot Execute()
    {
        var current = _simulation.GetCurrentSnapshot();
        _commands.Append(new SimulationCommandRecord
        {
            Type = SimulationCommandType.AdvanceTick,
            TickBefore = current.Tick,
        });

        return _simulation.AdvanceOneTick();
    }
}
