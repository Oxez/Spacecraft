// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Database;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Repository)]
public sealed class StationStateRepository : Repository<int, StationSnapshot>
{
    private const int CurrentSnapshotKey = 1;

    public StationStateRepository() : base(_ => CurrentSnapshotKey)
    {
        Insert(StationSnapshot.CreateDefault());
    }

    public StationSnapshot GetCurrent()
    {
        return GetSafe(CurrentSnapshotKey).Clone();
    }

    public void Save(StationSnapshot snapshot)
    {
        Insert(snapshot.Clone());
    }

    public void Reset()
    {
        Save(StationSnapshot.CreateDefault());
    }
}
