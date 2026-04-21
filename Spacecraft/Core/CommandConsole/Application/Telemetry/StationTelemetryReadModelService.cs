// Author Oxe

using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationTelemetryReadModelService
{
    private readonly StationEvents                     _events  = null!;
    private readonly StationTelemetryHistoryRepository _history = null!;

    private void Init()
    {
        _events.SnapshotUpdated.AddListener(snapshot => _history.Append(snapshot));
    }
}
