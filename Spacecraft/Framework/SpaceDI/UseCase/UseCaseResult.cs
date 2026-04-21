// Author Oxe

using Spacecraft.Framework.SpaceDI.Log;
namespace Spacecraft.Framework.SpaceDI.UseCase;

public readonly struct UseCaseResult<R, S> where S : struct, Enum
{
    private readonly S      _status;
    private readonly R      _returns;
    private readonly string _message;

    public S                Status  => _status;

    public R                Returns => _returns;

    public UseCaseResult(S status, R returns) : this(status, returns, "")
    {
    }

    public UseCaseResult(S status, R returns, ILog? log = null) : this(status, returns, "", log)
    {
    }

    public UseCaseResult(S status, R returns, string message = "", ILog? log = null)
    {
        _status = status;
        _message = message;
        _returns = returns;

        Log(log);
    }

    private void Log(ILog? log)
    {
        if (log != null)
        {
            var logType = LogType.Info;
            if (IsOk)
                logType = LogType.Success;
            else if (IsError)
                logType = LogType.Error;
            else if (IsWarn)
                logType = LogType.Warn;
            log.Write($"[{log.Reference}][{_status}] "+_message, logType);
        }
    }


    public string Message   => _message;

    public bool IsOk        => UseCaseEnumHelper<S>.IsOK(_status);
    public bool IsWarn      => UseCaseEnumHelper<S>.IsWarning(_status);
    public bool IsError     => UseCaseEnumHelper<S>.IsError(_status);
}
