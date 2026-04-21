// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Database;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Repository)]
public sealed class StationJournalRepository() : Repository<int, StationEventRecord>(entry => entry.Sequence)
{
    private int _sequence;

    public new IReadOnlyList<StationEventRecord> GetAll()
    {
        return base.GetAll()
            .OrderByDescending(entry => entry.Sequence)
            .Select(Clone)
            .ToList();
    }

    public void Append(StationEventRecord entry)
    {
        entry.Sequence = ++_sequence;
        Insert(Clone(entry));

        var overflow = base.GetAll().OrderByDescending(item => item.Sequence).Skip(120).ToList();
        foreach (var oldEntry in overflow)
            Delete(oldEntry);
    }

    public void Reset()
    {
        _sequence = 0;
        Clear();
    }

    public void ReplaceAll(IEnumerable<StationEventRecord> entries)
    {
        Reset();
        foreach (var entry in entries.OrderBy(item => item.Sequence))
        {
            _sequence = Math.Max(_sequence, entry.Sequence);
            Insert(Clone(entry));
        }
    }

    private static StationEventRecord Clone(StationEventRecord entry)
    {
        return new StationEventRecord
        {
            Sequence = entry.Sequence,
            Code = entry.Code,
            Title = entry.Title,
            Message = entry.Message,
            Category = entry.Category,
            Severity = entry.Severity,
            Tick = entry.Tick,
            TickLabel = entry.TickLabel,
        };
    }
}
