// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class ReplaySimulationUseCase
{
    private readonly StationReplayService               _replay     = null!;
    private readonly StationSimulationService           _simulation = null!;
    private readonly SimulationCommandJournalRepository _commands   = null!;

    public ReplayVerificationResult Execute()
    {
        return _replay.VerifyDeterminism(_commands.GetAll(), _simulation.GetCurrentSnapshot());
    }
}
