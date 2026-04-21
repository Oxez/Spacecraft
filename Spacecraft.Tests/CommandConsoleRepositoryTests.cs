// Author Oxe

using Spacecraft.Core.CommandConsole.Application;
using Spacecraft.Core.CommandConsole.Domain;
using Xunit;

namespace Spacecraft.Tests;

public class CommandConsoleRepositoryTests
{
    [Fact]
    public void StationJournalRepositoryCapsEntriesAndReturnsNewestFirst()
    {
        var repository = new StationJournalRepository();

        for (var i = 1; i <= 125; i++)
        {
            repository.Append(new StationEventRecord
            {
                Code = $"Code-{i}",
                Title = $"Entry {i}",
                Message = "Synthetic journal entry",
                Category = "Tests",
                Severity = AlarmSeverity.Advisory,
                Tick = i,
                TickLabel = $"T+{i:0000}",
            });
        }

        var items = repository.GetAll();

        Assert.Equal(120, items.Count);
        Assert.Equal(125, items[0].Sequence);
        Assert.Equal(6, items[^1].Sequence);
        Assert.Equal(Enumerable.Range(6, 120).Reverse(), items.Select(item => item.Sequence));
    }

    [Fact]
    public void SimulationCommandJournalRepositoryReplaceAllPreservesSequenceOrder()
    {
        var repository = new SimulationCommandJournalRepository();

        repository.ReplaceAll(
        [
            new SimulationCommandRecord { Sequence = 3, Type = SimulationCommandType.AdvanceTick, TickBefore = 2 },
            new SimulationCommandRecord { Sequence = 1, Type = SimulationCommandType.Reset, TickBefore = 0 },
            new SimulationCommandRecord
            {
                Sequence = 2,
                Type = SimulationCommandType.LoadSnapshot,
                TickBefore = 0,
                SnapshotPayload = StationSnapshot.CreateDefault()
            },
        ]);

        var commands = repository.GetAll();

        Assert.Equal([1, 2, 3], commands.Select(command => command.Sequence));
        Assert.Equal(
            [SimulationCommandType.Reset, SimulationCommandType.LoadSnapshot, SimulationCommandType.AdvanceTick],
            commands.Select(command => command.Type));
        Assert.NotNull(commands[1].SnapshotPayload);
    }

    [Fact]
    public void TelemetryHistoryRepositoryKeepsLatestFortySnapshots()
    {
        var repository = new StationTelemetryHistoryRepository();

        for (var tick = 0; tick < 55; tick++)
        {
            var snapshot = StationSnapshot.CreateDefault();
            snapshot.Tick = tick;
            repository.Append(snapshot);
        }

        var history = repository.GetRecent();

        Assert.Equal(40, history.Count);
        Assert.Equal(Enumerable.Range(15, 40), history.Select(snapshot => snapshot.Tick));
    }
}
