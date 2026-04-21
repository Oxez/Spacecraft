// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class ResetSimulationUseCase
{
    private readonly StationSimulationService           _simulation = null!;
    private readonly SimulationCommandJournalRepository _commands   = null!;

    public StationSnapshot Execute()
    {
        _commands.Clear();
        var snapshot = _simulation.Reset();
        _commands.Append(new SimulationCommandRecord
        {
            Type = SimulationCommandType.Reset,
            TickBefore = snapshot.Tick,
        });
        return snapshot;
    }
}
