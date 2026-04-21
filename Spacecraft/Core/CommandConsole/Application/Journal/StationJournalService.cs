// Author Oxe

using Microsoft.Extensions.Logging;
using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationJournalService
{
    private readonly StationEvents                  _events    = null!;
    private readonly StationJournalRepository       _journal   = null!;
    private readonly StationEventFormatter          _formatter = null!;
    private readonly ILogger<StationJournalService> _logger    = null!;

    private void Init()
    {
        _events.PowerLow.AddListener(Append);
        _events.LeakDetected.AddListener(Append);
        _events.ModuleOffline.AddListener(Append);
        _events.RepairStarted.AddListener(Append);
        _events.ResearchCompleted.AddListener(Append);
        _events.CrewStressIncreased.AddListener(Append);
    }

    private void Append(IStationDomainEvent domainEvent)
    {
        var entry = _formatter.Format(domainEvent);
        _journal.Append(entry);
        _events.JournalAppended.OnEvent(entry);
        _logger.LogInformation("{Code} at tick {Tick}: {Message}", entry.Code, entry.Tick, entry.Message);
    }
}
