// Author Oxe

using System.Text.Json;
using Spacecraft.Core.CommandConsole.Application;
using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI;
using Xunit;

namespace Spacecraft.Tests;

public class CommandConsoleSimulationTests
{
    [Fact]
    public void SimulationMaintainsCoreInvariantsAcrossTicks()
    {
        var instance = CreateIsolatedInstance();
        var tickUseCase = Space.Resolve<AdvanceSimulationTickUseCase>(instance);
        var getSnapshot = Space.Resolve<GetCurrentStationSnapshotUseCase>(instance);

        for (var i = 0; i < 50; i++)
            tickUseCase.Execute();

        var snapshot = getSnapshot.Execute();

        Assert.InRange(snapshot.Power.Value, 0, 100);
        Assert.InRange(snapshot.Oxygen.Value, 0, 100);
        Assert.InRange(snapshot.Crew.Value, 0, 100);
        Assert.InRange(snapshot.Logistics.Value, 0, 100);
        Assert.InRange(snapshot.Research.Value, 0, 120);
        Assert.All(snapshot.Modules, module => Assert.InRange(module.Integrity, 0, 100));
        Assert.Equal(6, snapshot.Modules.Count);
    }

    [Fact]
    public void ReplayMatchesStateAfterCommandSequence()
    {
        var instance = CreateIsolatedInstance();
        var tickUseCase = Space.Resolve<AdvanceSimulationTickUseCase>(instance);
        var resetUseCase = Space.Resolve<ResetSimulationUseCase>(instance);
        var replayUseCase = Space.Resolve<ReplaySimulationUseCase>(instance);
        var getSnapshot = Space.Resolve<GetCurrentStationSnapshotUseCase>(instance);

        for (var i = 0; i < 6; i++)
            tickUseCase.Execute();

        resetUseCase.Execute();

        for (var i = 0; i < 4; i++)
            tickUseCase.Execute();

        var snapshot = getSnapshot.Execute();
        var replay = replayUseCase.Execute();

        Assert.True(replay.IsDeterministic);
        Assert.Equal(snapshot.Tick, replay.FinalTick);
        Assert.Equal(5, replay.CommandCount);
    }

    [Fact]
    public void TelemetryHistoryRetainsLatestFortyTicksInOrder()
    {
        var instance = CreateIsolatedInstance();
        var tickUseCase = Space.Resolve<AdvanceSimulationTickUseCase>(instance);
        var telemetryUseCase = Space.Resolve<GetTelemetryHistoryUseCase>(instance);

        for (var i = 0; i < 50; i++)
            tickUseCase.Execute();

        var history = telemetryUseCase.Execute();

        Assert.Equal(40, history.Count);
        Assert.Equal(Enumerable.Range(11, 40), history.Select(snapshot => snapshot.Tick));
    }

    [Fact]
    public void ResetClearsJournalAndRestartsCommandSequence()
    {
        var instance = CreateIsolatedInstance();
        var tickUseCase = Space.Resolve<AdvanceSimulationTickUseCase>(instance);
        var resetUseCase = Space.Resolve<ResetSimulationUseCase>(instance);
        var replayUseCase = Space.Resolve<ReplaySimulationUseCase>(instance);
        var journalUseCase = Space.Resolve<GetStationJournalUseCase>(instance);
        var commandRepository = Space.Resolve<SimulationCommandJournalRepository>(instance);

        for (var i = 0; i < 35; i++)
            tickUseCase.Execute();

        Assert.NotEmpty(journalUseCase.Execute());

        var snapshot = resetUseCase.Execute();
        var replay = replayUseCase.Execute();
        var commands = commandRepository.GetAll();

        Assert.Equal(0, snapshot.Tick);
        Assert.Empty(journalUseCase.Execute());
        Assert.Single(commands);
        Assert.Equal(1, commands[0].Sequence);
        Assert.Equal(SimulationCommandType.Reset, commands[0].Type);
        Assert.True(replay.IsDeterministic);
        Assert.Equal(1, replay.CommandCount);
        Assert.Equal(0, replay.FinalTick);
    }

    [Fact]
    public void SaveAndLoadArchiveRestoresSnapshotJournalHistoryAndCommands()
    {
        var instance = CreateIsolatedInstance();
        var tickUseCase = Space.Resolve<AdvanceSimulationTickUseCase>(instance);
        var resetUseCase = Space.Resolve<ResetSimulationUseCase>(instance);
        var saveUseCase = Space.Resolve<SaveStationSnapshotUseCase>(instance);
        var loadUseCase = Space.Resolve<LoadStationSnapshotUseCase>(instance);
        var snapshotUseCase = Space.Resolve<GetCurrentStationSnapshotUseCase>(instance);
        var journalUseCase = Space.Resolve<GetStationJournalUseCase>(instance);
        var telemetryUseCase = Space.Resolve<GetTelemetryHistoryUseCase>(instance);
        var replayUseCase = Space.Resolve<ReplaySimulationUseCase>(instance);
        var commandRepository = Space.Resolve<SimulationCommandJournalRepository>(instance);
        var persistence = Space.Resolve<StationSnapshotPersistenceService>(instance);

        using var fileScope = new FileRestoreScope(persistence.SnapshotPath, persistence.ArchivePath);

        for (var i = 0; i < 36; i++)
            tickUseCase.Execute();

        var expectedSnapshot = snapshotUseCase.Execute();
        var expectedJournal = journalUseCase.Execute().Select(CloneJournalEntry).ToList();
        var expectedHistory = telemetryUseCase.Execute().Select(snapshot => snapshot.Clone()).ToList();
        var expectedCommands = commandRepository.GetAll().Select(command => command.Clone()).ToList();

        Assert.NotEmpty(expectedJournal);
        Assert.NotEmpty(expectedHistory);
        Assert.NotEmpty(expectedCommands);

        saveUseCase.Execute();

        resetUseCase.Execute();
        tickUseCase.Execute();
        tickUseCase.Execute();

        var restored = loadUseCase.Execute();

        Assert.NotNull(restored);
        Assert.Equal(Serialize(expectedSnapshot), Serialize(restored!));
        Assert.Equal(Serialize(expectedSnapshot), Serialize(snapshotUseCase.Execute()));
        Assert.Equal(expectedJournal.Select(item => item.Sequence), journalUseCase.Execute().Select(item => item.Sequence));
        Assert.Equal(expectedJournal.Select(item => item.Title), journalUseCase.Execute().Select(item => item.Title));
        Assert.Equal(expectedHistory.Select(item => item.Tick), telemetryUseCase.Execute().Select(item => item.Tick));
        Assert.Equal(expectedCommands.Select(item => item.Sequence), commandRepository.GetAll().Select(item => item.Sequence));
        Assert.Equal(expectedCommands.Select(item => item.Type), commandRepository.GetAll().Select(item => item.Type));

        var replay = replayUseCase.Execute();
        Assert.True(replay.IsDeterministic);
        Assert.Equal(expectedSnapshot.Tick, replay.FinalTick);
        Assert.Equal(expectedCommands.Count, replay.CommandCount);
    }

    [Fact]
    public void ReplaySupportsLoadSnapshotCommands()
    {
        var instance = CreateIsolatedInstance();
        var replayService = Space.Resolve<StationReplayService>(instance);
        var kernel = Space.Resolve<StationSimulationKernel>(instance);

        var payload = StationSnapshot.CreateDefault();
        payload.Tick = 12;
        payload.Power.Value = 41;
        payload.Oxygen.Value = 56;
        payload.Crew.Value = 63;

        var commands = new[]
        {
            new SimulationCommandRecord { Sequence = 3, Type = SimulationCommandType.AdvanceTick, TickBefore = 12 },
            new SimulationCommandRecord { Sequence = 2, Type = SimulationCommandType.LoadSnapshot, TickBefore = 1, SnapshotPayload = payload.Clone() },
            new SimulationCommandRecord { Sequence = 1, Type = SimulationCommandType.AdvanceTick, TickBefore = 0 },
        };

        var replayed = replayService.Replay(commands);
        var expected = kernel.AdvanceOneTick(payload).Snapshot;

        Assert.Equal(Serialize(expected), Serialize(replayed));
    }

    [Fact]
    public void SpaceResolvesCoreCommandConsoleUseCases()
    {
        var instance = CreateIsolatedInstance();

        Assert.NotNull(Space.Resolve<AdvanceSimulationTickUseCase>(instance));
        Assert.NotNull(Space.Resolve<ResetSimulationUseCase>(instance));
        Assert.NotNull(Space.Resolve<SaveStationSnapshotUseCase>(instance));
        Assert.NotNull(Space.Resolve<LoadStationSnapshotUseCase>(instance));
        Assert.NotNull(Space.Resolve<GetCurrentStationSnapshotUseCase>(instance));
        Assert.NotNull(Space.Resolve<GetStationJournalUseCase>(instance));
        Assert.NotNull(Space.Resolve<GetTelemetryHistoryUseCase>(instance));
        Assert.NotNull(Space.Resolve<ReplaySimulationUseCase>(instance));
    }

    private static string CreateIsolatedInstance()
    {
        var instance = $"test-{Guid.NewGuid():N}";
        Space.Create(instance);
        return instance;
    }

    private static string Serialize(StationSnapshot snapshot)
    {
        return JsonSerializer.Serialize(snapshot);
    }

    private static StationEventRecord CloneJournalEntry(StationEventRecord entry)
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

    private sealed class FileRestoreScope(params string[] paths) : IDisposable
    {
        private readonly FileSnapshot[] _snapshots = paths.Select(FileSnapshot.Capture).ToArray();

        public void Dispose()
        {
            foreach (var snapshot in _snapshots)
                snapshot.Restore();
        }

        private sealed class FileSnapshot(string path, bool existed, string? content)
        {
            public static FileSnapshot Capture(string path)
            {
                return File.Exists(path)
                    ? new FileSnapshot(path, true, File.ReadAllText(path))
                    : new FileSnapshot(path, false, null);
            }

            public void Restore()
            {
                if (existed)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    File.WriteAllText(path, content!);
                    return;
                }

                if (File.Exists(path))
                    File.Delete(path);
            }
        }
    }
}
