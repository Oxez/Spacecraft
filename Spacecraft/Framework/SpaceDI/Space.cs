// Author Oxe

namespace Spacecraft.Framework.SpaceDI;

public class Space
{
    private static Space? CORE;

    private static readonly Dictionary<string, SpaceInstance> _instances = new();

    public static SpaceInstance Instance(string instanceName)
    {
        if (_instances.TryGetValue(instanceName, out var instance))
            return instance;

        throw new InvalidOperationException($"Space instance '{instanceName}' is not registered.");
    }

    public static Space Core()
    {
        return CORE ??= new Space();
    }

    public static object Resolve(string instanceName, Type type) => Instance(instanceName).TryResolve(type);
    public static T Resolve<T>(string instanceName) where T : class => Instance(instanceName).TryResolve<T>();
    public static T Resolve<T>(string? instanceName, T _) where T : class =>
        Resolve<T>(instanceName ?? throw new ArgumentNullException(nameof(instanceName)));

    public static void Create(params string[] instanceNames)
    {
        Core();
        foreach (var instanceName in instanceNames)
            _instances.Add(instanceName, new SpaceInstance(instanceName));
    }
}
