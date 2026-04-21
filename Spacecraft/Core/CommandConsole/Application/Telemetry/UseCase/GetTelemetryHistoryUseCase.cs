// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.UseCase)]
public sealed class GetTelemetryHistoryUseCase
{
    private readonly StationTelemetryHistoryRepository _history = null!;

    public IReadOnlyList<StationSnapshot> Execute()
    {
        return _history.GetRecent();
    }
}
