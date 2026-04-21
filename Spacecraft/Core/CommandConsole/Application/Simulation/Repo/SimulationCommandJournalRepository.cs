// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Database;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Repository)]
public sealed class SimulationCommandJournalRepository() : Repository<int, SimulationCommandRecord>(command => command.Sequence)
{
    public new IReadOnlyList<SimulationCommandRecord> GetAll()
    {
        return base.GetAll().OrderBy(command => command.Sequence).Select(command => command.Clone()).ToList();
    }

    public void Append(SimulationCommandRecord command)
    {
        command.Sequence = Count() + 1;
        Insert(command.Clone());
    }

    public new void Clear()
    {
        base.Clear();
    }

    public void ReplaceAll(IEnumerable<SimulationCommandRecord> commands)
    {
        Clear();
        foreach (var command in commands.OrderBy(command => command.Sequence))
            Insert(command.Clone());
    }
}
