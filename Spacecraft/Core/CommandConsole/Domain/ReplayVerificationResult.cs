namespace Spacecraft.Core.CommandConsole.Domain;

public class ReplayVerificationResult
{
    public bool IsDeterministic { get; init; }
    public int CommandCount { get; init; }
    public int FinalTick { get; init; }
}
