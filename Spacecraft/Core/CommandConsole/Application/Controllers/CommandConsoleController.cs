// Author Oxe

using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using Spacecraft.Core.CommandConsole.Application;
using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Presentation;

[Injectable(InjectableType.Controller, null, null, typeof(StationSimulationService))]
public sealed class CommandConsoleController : ObservableObject
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(900) };
    private static readonly string[] AccentPalette = ["#FFFFFF", "#FFFFFF", "#FFFFFF", "#CE5151", "#8F7D3C", "#E1C96A"];

    private readonly AdvanceSimulationTickUseCase      _advanceTick         = null!;
    private readonly ResetSimulationUseCase            _resetSimulation     = null!;
    private readonly SaveStationSnapshotUseCase        _saveSnapshot        = null!;
    private readonly LoadStationSnapshotUseCase        _loadSnapshot        = null!;
    private readonly GetCurrentStationSnapshotUseCase  _getSnapshot         = null!;
    private readonly GetStationJournalUseCase          _getJournal          = null!;
    private readonly GetTelemetryHistoryUseCase        _getTelemetryHistory = null!;
    private readonly ReplaySimulationUseCase           _replaySimulation    = null!;
    private readonly StationEvents                     _events              = null!;
    private readonly ILogger<CommandConsoleController> _logger              = null!;

    private string _missionClock = "T+0000";
    private string _statusLine = "Awaiting telemetry";
    private string _simulationState = "Paused";
    private string _archiveState = "No mission archive saved";
    private string _replayState = "Replay not checked";
    private string _researchLabel = "Projects 00";
    private string _threatLevel = "Quiet";
    private string _commandCount = "0 cmds";
    private string _archiveHint = "Archive sync idle";
    private string _alarmCount = "0 alarms";
    private string _journalCount = "0 entries";
    private bool _isAlarmDrawerOpen;
    private bool _isJournalDrawerOpen;
    private bool _isArchiveDrawerOpen;

    public CommandConsoleController()
    {
        TickCommand = new RelayCommand(Tick);
        ToggleSimulationCommand = new RelayCommand(ToggleSimulation);
        ResetCommand = new RelayCommand(ResetSimulation);
        SaveSnapshotCommand = new RelayCommand(SaveArchive);
        LoadSnapshotCommand = new RelayCommand(LoadArchive);
        ToggleAlarmDrawerCommand = new RelayCommand(ToggleAlarmDrawer);
        ToggleJournalDrawerCommand = new RelayCommand(ToggleJournalDrawer);
        ToggleArchiveDrawerCommand = new RelayCommand(ToggleArchiveDrawer);
        CloseDrawersCommand = new RelayCommand(CloseDrawers);

        StatusCards =
        [
            new StatusCardViewModel(),
            new StatusCardViewModel(),
            new StatusCardViewModel(),
            new StatusCardViewModel(),
            new StatusCardViewModel(),
            new StatusCardViewModel(),
        ];

        TrendCards =
        [
            new TrendCardViewModel { Accent = "#67E8F9" },
            new TrendCardViewModel { Accent = "#F59E0B" },
            new TrendCardViewModel { Accent = "#A78BFA" },
        ];

        Modules = [];
        ActiveAlarms = [];
        Journal = [];
        AlarmPreview = [];
        JournalPreview = [];

        _timer.Tick += (_, _) => Tick();
    }

    public string WindowTitle => "Spacecraft / Colony Command Console";

    public string MissionClock
    {
        get => _missionClock;
        set => SetProperty(ref _missionClock, value);
    }

    public string StatusLine
    {
        get => _statusLine;
        set => SetProperty(ref _statusLine, value);
    }

    public string SimulationState
    {
        get => _simulationState;
        set => SetProperty(ref _simulationState, value);
    }

    public string ArchiveState
    {
        get => _archiveState;
        set => SetProperty(ref _archiveState, value);
    }

    public string ReplayState
    {
        get => _replayState;
        set => SetProperty(ref _replayState, value);
    }

    public string ResearchLabel
    {
        get => _researchLabel;
        set => SetProperty(ref _researchLabel, value);
    }

    public string ThreatLevel
    {
        get => _threatLevel;
        set => SetProperty(ref _threatLevel, value);
    }

    public string CommandCount
    {
        get => _commandCount;
        set => SetProperty(ref _commandCount, value);
    }

    public string ArchiveHint
    {
        get => _archiveHint;
        set => SetProperty(ref _archiveHint, value);
    }

    public string AlarmCount
    {
        get => _alarmCount;
        set => SetProperty(ref _alarmCount, value);
    }

    public string JournalCount
    {
        get => _journalCount;
        set => SetProperty(ref _journalCount, value);
    }

    public bool IsAlarmDrawerOpen
    {
        get => _isAlarmDrawerOpen;
        set => SetProperty(ref _isAlarmDrawerOpen, value);
    }

    public bool IsJournalDrawerOpen
    {
        get => _isJournalDrawerOpen;
        set => SetProperty(ref _isJournalDrawerOpen, value);
    }

    public bool IsArchiveDrawerOpen
    {
        get => _isArchiveDrawerOpen;
        set => SetProperty(ref _isArchiveDrawerOpen, value);
    }

    private ObservableCollection<StatusCardViewModel> StatusCards { get; }
    private ObservableCollection<TrendCardViewModel> TrendCards { get; }
    private ObservableCollection<ModuleRowViewModel> Modules { get; }
    private ObservableCollection<AlarmRowViewModel> ActiveAlarms { get; }
    private ObservableCollection<AlarmRowViewModel> AlarmPreview { get; }
    private ObservableCollection<JournalRowViewModel> Journal { get; }
    private ObservableCollection<JournalRowViewModel> JournalPreview { get; }

    public ICommand TickCommand { get; }
    public ICommand ToggleSimulationCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SaveSnapshotCommand { get; }
    public ICommand LoadSnapshotCommand { get; }
    public ICommand ToggleAlarmDrawerCommand { get; }
    public ICommand ToggleJournalDrawerCommand { get; }
    public ICommand ToggleArchiveDrawerCommand { get; }
    public ICommand CloseDrawersCommand { get; }

    private void Init()
    {
        _events.SnapshotUpdated.AddListener(ApplySnapshot);
        _events.JournalAppended.AddListener(PrependJournalEntry);

        RebuildJournal();
        ApplySnapshot(_getSnapshot.Execute());
        RefreshReplayState();
    }

    private void Tick()
    {
        _advanceTick.Execute();
        RefreshReplayState();
    }

    private void ToggleSimulation()
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
            SimulationState = "Paused";
            _logger.LogInformation("Simulation paused");
            return;
        }

        _timer.Start();
        SimulationState = "Realtime";
        _logger.LogInformation("Simulation resumed");
    }

    private void ResetSimulation()
    {
        _timer.Stop();
        SimulationState = "Paused";
        _resetSimulation.Execute();
        Journal.Clear();
        RebuildJournal();
        ApplySnapshot(_getSnapshot.Execute());
        ArchiveState = "Mission returned to baseline";
        ArchiveHint = "Archive history restarted";
        RefreshReplayState();
    }

    private void SaveArchive()
    {
        var path = _saveSnapshot.Execute();
        var fileName = Path.GetFileName(path);
        ArchiveState = $"Archive stored: {fileName}";
        ArchiveHint = $"Local archive written to {fileName}";
    }

    private void LoadArchive()
    {
        var snapshot = _loadSnapshot.Execute();
        if (snapshot == null)
        {
            ArchiveState = "No mission archive found";
            ArchiveHint = "Create an archive before loading";
            return;
        }

        _timer.Stop();
        SimulationState = "Paused";
        Journal.Clear();
        RebuildJournal();
        ApplySnapshot(snapshot);
        ArchiveState = $"Archive restored: tick {snapshot.Tick:0000}";
        ArchiveHint = "History, journal and snapshot recovered";
        RefreshReplayState();
    }

    private void ToggleAlarmDrawer()
    {
        var next = !IsAlarmDrawerOpen;
        CloseDrawers();
        IsAlarmDrawerOpen = next;
    }

    private void ToggleJournalDrawer()
    {
        var next = !IsJournalDrawerOpen;
        CloseDrawers();
        IsJournalDrawerOpen = next;
    }

    private void ToggleArchiveDrawer()
    {
        var next = !IsArchiveDrawerOpen;
        CloseDrawers();
        IsArchiveDrawerOpen = next;
    }

    private void CloseDrawers()
    {
        IsAlarmDrawerOpen = false;
        IsJournalDrawerOpen = false;
        IsArchiveDrawerOpen = false;
    }

    private void ApplySnapshot(StationSnapshot snapshot)
    {
        MissionClock = $"T+{snapshot.Tick:0000}";
        ResearchLabel = $"Projects {snapshot.CompletedResearchProjects:00}";
        StatusLine = BuildStatusLine(snapshot);
        ThreatLevel = BuildThreatLevel(snapshot);

        ApplyCard(StatusCards[0], snapshot.Power, AccentPalette[0]);
        ApplyCard(StatusCards[1], snapshot.Oxygen, AccentPalette[1]);
        ApplyCard(StatusCards[2], snapshot.Crew, AccentPalette[2]);
        ApplyCard(StatusCards[3], snapshot.Logistics, AccentPalette[3]);
        ApplyCard(StatusCards[4], snapshot.Repairs, AccentPalette[4]);
        ApplyCard(StatusCards[5], snapshot.Research, AccentPalette[5]);

        Modules.Clear();
        foreach (var module in snapshot.Modules.OrderBy(module => module.Name))
        {
            Modules.Add(new ModuleRowViewModel
            {
                Name = module.Name,
                Integrity = $"{module.Integrity:0.0}%",
                Crew = $"{module.CrewAssigned:0}",
                State = module.IsUnderRepair ? "Repairing" : module.Health.ToString(),
                Summary = module.Summary,
            });
        }

        ActiveAlarms.Clear();
        foreach (var alarm in snapshot.ActiveAlarms)
        {
            ActiveAlarms.Add(new AlarmRowViewModel
            {
                Code = alarm.Code,
                Title = alarm.Title,
                Message = alarm.Message,
                Severity = alarm.Severity.ToString(),
            });
        }

        AlarmPreview.Clear();
        foreach (var alarm in ActiveAlarms.Take(3))
            AlarmPreview.Add(alarm);
        AlarmCount = $"{ActiveAlarms.Count:0} alarms";

        RefreshTrends();
    }

    private void RebuildJournal()
    {
        foreach (var entry in _getJournal.Execute().Reverse())
            PrependJournalEntry(entry);
    }

    private void PrependJournalEntry(StationEventRecord entry)
    {
        var row = new JournalRowViewModel
        {
            Tick = entry.TickLabel,
            Title = entry.Title,
            Message = entry.Message,
            Severity = entry.Severity.ToString(),
        };
        Journal.Insert(0, row);

        while (Journal.Count > 40)
            Journal.RemoveAt(Journal.Count - 1);

        JournalPreview.Clear();
        foreach (var preview in Journal.Take(4))
            JournalPreview.Add(preview);
        JournalCount = $"{Journal.Count:0} entries";
    }

    private void RefreshTrends()
    {
        var history = _getTelemetryHistory.Execute().TakeLast(16).ToList();
        CommandCount = $"{Math.Max(history.Count - 1, 0):0} ticks buffered";

        ApplyTrend(TrendCards[0], "Power Trace", history.Select(item => item.Power.Value).ToList(), "%", "#67E8F9");
        ApplyTrend(TrendCards[1], "Oxygen Trace", history.Select(item => item.Oxygen.Value).ToList(), "%", "#F59E0B");
        ApplyTrend(TrendCards[2], "Crew Stress", history.Select(item => item.Crew.Value).ToList(), "%", "#A78BFA");
    }

    private void RefreshReplayState()
    {
        var result = _replaySimulation.Execute();
        ReplayState = result.IsDeterministic
            ? $"Replay verified / {result.CommandCount:0} cmds"
            : $"Replay mismatch / {result.CommandCount:0} cmds";
    }

    private static void ApplyCard(StatusCardViewModel card, StationSubsystemSnapshot subsystem, string accent)
    {
        card.Name = subsystem.Name;
        card.Value = $"{subsystem.Value:0.0}{subsystem.Unit}";
        card.Summary = subsystem.Summary;
        card.Health = subsystem.Health.ToString();
        card.Accent = accent;
    }

    private static void ApplyTrend(TrendCardViewModel card, string name, IReadOnlyList<double> values, string unit, string accent)
    {
        card.Name = name;
        card.Accent = accent;

        if (values.Count == 0)
        {
            card.Current = "--";
            card.Delta = "No telemetry";
            card.Points = "12,52 208,52";
            return;
        }

        var current = values[^1];
        var previous = values.Count > 1 ? values[^2] : current;
        var delta = current - previous;
        card.Current = $"{current:0.0}{unit}";
        card.Delta = $"{(delta >= 0 ? "+" : string.Empty)}{delta:0.0}{unit} since last tick";
        card.Points = BuildPoints(values);
    }

    private static string BuildPoints(IReadOnlyList<double> values)
    {
        if (values.Count == 1)
            return "12,52 208,52";

        var min = values.Min();
        var max = values.Max();
        var range = Math.Max(max - min, 1);
        var points = new List<string>(values.Count);
        const double width = 220;
        const double height = 78;
        const double horizontalPadding = 12;
        const double verticalPadding = 12;

        var sampledValues = values.Count > 12
            ? values.Skip(values.Count - 12).ToList()
            : values.ToList();

        min = sampledValues.Min();
        max = sampledValues.Max();
        range = Math.Max(max - min, 1);
        points = new List<string>(sampledValues.Count);

        for (var i = 0; i < sampledValues.Count; i++)
        {
            var x = horizontalPadding + (i * ((width - (horizontalPadding * 2)) / Math.Max(sampledValues.Count - 1, 1)));
            var normalized = (sampledValues[i] - min) / range;
            var y = (height - verticalPadding) - (normalized * (height - (verticalPadding * 2)));
            points.Add($"{x:0.##},{y:0.##}");
        }

        return string.Join(" ", points);
    }

    private static string BuildStatusLine(StationSnapshot snapshot)
    {
        if (snapshot.ActiveAlarms.Count == 0)
            return "All command layers nominal";

        var criticalCount = snapshot.ActiveAlarms.Count(alarm => alarm.Severity == AlarmSeverity.Critical);
        return criticalCount > 0
            ? $"{criticalCount} critical alarms require action"
            : $"{snapshot.ActiveAlarms.Count} advisory channels active";
    }

    private static string BuildThreatLevel(StationSnapshot snapshot)
    {
        var criticalCount = snapshot.ActiveAlarms.Count(alarm => alarm.Severity == AlarmSeverity.Critical);
        if (criticalCount >= 3)
            return "Red";
        if (criticalCount > 0)
            return "Amber";
        if (snapshot.ActiveAlarms.Count > 0)
            return "Watch";
        return "Quiet";
    }
}
