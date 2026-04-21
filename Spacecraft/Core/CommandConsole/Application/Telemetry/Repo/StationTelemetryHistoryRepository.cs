// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Database;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Repository)]
public sealed class StationTelemetryHistoryRepository() : Repository<int, StationSnapshot>(snapshot => snapshot.Tick)
{
    private const int MaxItems = 40;

    public IReadOnlyList<StationSnapshot> GetRecent()
    {
        return GetAll().OrderBy(snapshot => snapshot.Tick).Select(snapshot => snapshot.Clone()).ToList();
    }

    public void Append(StationSnapshot snapshot)
    {
        Insert(snapshot.Clone());
        var overflow = GetAll().OrderByDescending(item => item.Tick).Skip(MaxItems).ToList();
        foreach (var oldSnapshot in overflow)
            Delete(oldSnapshot);
    }

    public void ReplaceAll(IEnumerable<StationSnapshot> snapshots)
    {
        Clear();
        foreach (var snapshot in snapshots.TakeLast(MaxItems))
            Insert(snapshot.Clone());
    }
}
