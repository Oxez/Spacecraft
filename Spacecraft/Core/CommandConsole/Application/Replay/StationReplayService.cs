// Author Oxe

using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationReplayService
{
    private readonly StationSimulationKernel _kernel = null!;

    public ReplayVerificationResult VerifyDeterminism(IReadOnlyList<SimulationCommandRecord> commands, StationSnapshot expected)
    {
        var replayed = Replay(commands);
        return new ReplayVerificationResult
        {
            IsDeterministic = AreEqual(replayed, expected),
            CommandCount = commands.Count,
            FinalTick = replayed.Tick,
        };
    }

    public StationSnapshot Replay(IReadOnlyList<SimulationCommandRecord> commands)
    {
        var snapshot = StationSnapshot.CreateDefault();
        foreach (var command in commands.OrderBy(command => command.Sequence))
        {
            switch (command.Type)
            {
                case SimulationCommandType.AdvanceTick:
                    snapshot = _kernel.AdvanceOneTick(snapshot).Snapshot;
                    break;
                case SimulationCommandType.Reset:
                    snapshot = StationSnapshot.CreateDefault();
                    break;
                case SimulationCommandType.LoadSnapshot:
                    snapshot = command.SnapshotPayload?.Clone()
                               ?? throw new InvalidOperationException("LoadSnapshot command requires embedded snapshot payload.");
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported simulation command '{command.Type}'.");
            }
        }

        return snapshot.Clone();
    }

    private static bool AreEqual(StationSnapshot left, StationSnapshot right)
    {
        return System.Text.Json.JsonSerializer.Serialize(left) == System.Text.Json.JsonSerializer.Serialize(right);
    }
}
