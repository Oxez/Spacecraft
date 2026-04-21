// Author Oxe

namespace Spacecraft.Core.CommandConsole.Presentation;

public sealed class StatusCardViewModel : ObservableObject
{
    private string _name = string.Empty;
    private string _value = string.Empty;
    private string _summary = string.Empty;
    private string _health = string.Empty;
    private string _accent = "#60A5FA";

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    public string Summary
    {
        get => _summary;
        set => SetProperty(ref _summary, value);
    }

    public string Health
    {
        get => _health;
        set => SetProperty(ref _health, value);
    }

    public string Accent
    {
        get => _accent;
        set => SetProperty(ref _accent, value);
    }
}

public sealed class ModuleRowViewModel : ObservableObject
{
    private string _name = string.Empty;
    private string _integrity = string.Empty;
    private string _crew = string.Empty;
    private string _state = string.Empty;
    private string _summary = string.Empty;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Integrity
    {
        get => _integrity;
        set => SetProperty(ref _integrity, value);
    }

    public string Crew
    {
        get => _crew;
        set => SetProperty(ref _crew, value);
    }

    public string State
    {
        get => _state;
        set => SetProperty(ref _state, value);
    }

    public string Summary
    {
        get => _summary;
        set => SetProperty(ref _summary, value);
    }
}

public sealed class AlarmRowViewModel : ObservableObject
{
    private string _code = string.Empty;
    private string _title = string.Empty;
    private string _message = string.Empty;
    private string _severity = string.Empty;

    public string Code
    {
        get => _code;
        set => SetProperty(ref _code, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public string Severity
    {
        get => _severity;
        set => SetProperty(ref _severity, value);
    }
}

public sealed class JournalRowViewModel : ObservableObject
{
    private string _tick = string.Empty;
    private string _title = string.Empty;
    private string _message = string.Empty;
    private string _severity = string.Empty;

    public string Tick
    {
        get => _tick;
        set => SetProperty(ref _tick, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public string Severity
    {
        get => _severity;
        set => SetProperty(ref _severity, value);
    }
}

public sealed class TrendCardViewModel : ObservableObject
{
    private string _name = string.Empty;
    private string _current = string.Empty;
    private string _delta = string.Empty;
    private string _points = string.Empty;
    private string _accent = "#38BDF8";

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Current
    {
        get => _current;
        set => SetProperty(ref _current, value);
    }

    public string Delta
    {
        get => _delta;
        set => SetProperty(ref _delta, value);
    }

    public string Points
    {
        get => _points;
        set => SetProperty(ref _points, value);
    }

    public string Accent
    {
        get => _accent;
        set => SetProperty(ref _accent, value);
    }
}
