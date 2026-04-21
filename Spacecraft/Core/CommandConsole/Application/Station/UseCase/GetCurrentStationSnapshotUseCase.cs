// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class GetCurrentStationSnapshotUseCase
{
    private readonly StationSimulationService _simulation = null!;

    public StationSnapshot Execute()
    {
        return _simulation.GetCurrentSnapshot();
    }
}
