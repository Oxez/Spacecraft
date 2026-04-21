// Author Oxe

namespace Spacecraft.Framework.SpaceDI.Log;

public class ILog
{
    public string  Reference { get; set; }

    public ILog(string reference)
    {
        Reference = reference;
    }

    public void Write(string message, LogType logType)
    {

    }
}
