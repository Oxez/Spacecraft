// Author Oxe

namespace Spacecraft.Framework.SpaceDI.Attr;

[AttributeUsage(AttributeTargets.Class)]
public class InjectableAttribute : Attribute
{
    public string? InstanceName { get; }
    public InjectableType Type { get; }
    public Type[] InitAfter { get; }
    public Type? BindType { get; }

    public InjectableAttribute(InjectableType type, Type? bindType = null, string? instanceName = null, params Type[] initAfter)
    {
        Type = type;
        BindType = bindType;
        InstanceName = instanceName;
        InitAfter = initAfter ?? Array.Empty<Type>();
    }
}
