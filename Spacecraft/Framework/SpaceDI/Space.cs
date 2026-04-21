// Author Oxe

namespace Spacecraft.Framework.SpaceDI;

public class Space
{
    private static Space?                            CORE;

    private static Dictionary<string, SpaceInstance> _instances = new Dictionary<string, SpaceInstance>();

    public static SpaceInstance Instance(string instanceName)
    {
        _instances.TryGetValue(instanceName, out SpaceInstance instance);
        return instance;
    }

    public  static Space? Core()
    {
        return CORE ?? (CORE = new Space());
    }

    public static object Resolve(string instanceName, Type type) => Instance(instanceName).TryResolve(type);
    public static T Resolve<T>(string instanceName) where T : class => Instance(instanceName).TryResolve<T>();
    public static T Resolve<T>(string? instanceName, T _) where T : class => Resolve<T>(instanceName);

    public static void Create(params string[] instanceNames)
    {
        Core();
        foreach (var instanceName in instanceNames)
            _instances.Add(instanceName, new SpaceInstance(instanceName));
    }
}
