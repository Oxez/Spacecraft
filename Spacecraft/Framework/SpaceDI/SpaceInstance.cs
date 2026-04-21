// Author Oxe

using System.Reflection;
using Microsoft.Extensions.Logging;
using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Event;
using Spacecraft.Framework.SpaceDI.Log;
namespace Spacecraft.Framework.SpaceDI;

public class SpaceInstance
{
     private string Name { get; init; }

    public SpaceInstance(string name)
    {
        Name = name;
        Create();
    }

    public Dictionary<Type, object> _services         { get; set; } = new Dictionary<Type, object>();
    public Dictionary<Type, object> _repositories     { get; set; } = new Dictionary<Type, object>();
    public Dictionary<Type, object> _controllers      { get; set; } = new Dictionary<Type, object>();
    public Dictionary<Type, object> _events           { get; set; } = new Dictionary<Type, object>();
    public Dictionary<Type, object> _usecases         { get; set; } = new Dictionary<Type, object>();

    public void Create()
    {
        InstancesCreate();
        FieldsInject();
        UseInitMethod(_repositories);
        UseInitMethod(_usecases);
        UseInitMethod(_services);
        UseInitMethod(_controllers);

        CheckNullFields(
            _repositories
                .Concat(_services)
                .Concat(_controllers)
                .Concat(_usecases)
                .GroupBy(kvp => kvp.Key)
                .Select(g => g.First())
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
    }

    private void CheckNullFields(Dictionary<Type, object> allObjects)
    {
        var nullFieldsByType = new Dictionary<Type, List<string>>();
        foreach (var kvp in allObjects)
        {
            var type = kvp.Key;
            var instance = kvp.Value;

            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            foreach (var field in fields)
            {
                if (field.IsDefined(typeof(InitIgnoreNullAttribute), inherit: true))
                    continue;

                var value = field.GetValue(instance);
                if (value == null)
                {
                    if (!nullFieldsByType.TryGetValue(type, out var list))
                    {
                        list = new List<string>();
                        nullFieldsByType[type] = list;
                    }
                    list.Add(field.Name);
                }
            }
        }

        if (nullFieldsByType.Count > 0)
        {
            var messageBuilder = new System.Text.StringBuilder();
            messageBuilder.AppendLine($"Found uninitialized (null) fields in {nullFieldsByType.Count} classes:");

            foreach (var kvp in nullFieldsByType)
            {
                var type = kvp.Key;
                var fieldsList = kvp.Value;
                messageBuilder.AppendLine($"- {type.FullName}:");

                foreach (var fieldName in fieldsList)
                {
                    messageBuilder.AppendLine($"    - {fieldName}");
                }
            }

            throw new InvalidOperationException(messageBuilder.ToString());
        }
    }

    private void UseInitMethod(Dictionary<Type, object> allObjects)
    {
        var graph = new Dictionary<Type, List<Type>>();
        var inDegree = new Dictionary<Type, int>();

        foreach (var kvp in allObjects)
        {
            var type = kvp.Key;
            var attr = type.GetCustomAttribute<InjectableAttribute>();

            if (!graph.ContainsKey(type))
                graph[type] = new List<Type>();

            if (attr == null)
                continue;

            foreach (var dep in attr.InitAfter)
            {
                if (!graph.ContainsKey(dep))
                    graph[dep] = new List<Type>();

                graph[dep].Add(type); // dep -> type
            }
        }

        foreach (var node in graph.Keys)
            inDegree[node] = 0;

        foreach (var deps in graph.Values)
        {
            foreach (var dep in deps)
            {
                if (inDegree.ContainsKey(dep))
                    inDegree[dep]++;
                else
                    inDegree[dep] = 1;
            }
        }

        var sorted = new List<Type>();
        var queue = new Queue<Type>(inDegree.Where(p => p.Value == 0).Select(p => p.Key));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            sorted.Add(current);

            if (!graph.ContainsKey(current))
                continue;

            foreach (var neighbor in graph[current])
            {
                inDegree[neighbor]--;
                if (inDegree[neighbor] == 0)
                    queue.Enqueue(neighbor);
            }
        }

        if (sorted.Count != allObjects.Count && sorted.Count < allObjects.Count)
        {
            var involved = allObjects.Keys
                .Except(sorted)
                .Select(t => t.FullName)
                .ToArray();

            var involved2 = sorted
                .Except(allObjects.Keys)
                .Select(t => t.FullName)
                .ToArray();

            var message = $"Cyclic dependency detected in InitAfter. Involved types:\n - {string.Join("\n - ", involved)}";
            var message2 = $"Cyclic dependency detected in InitAfter. Involved types:\n - {string.Join("\n - ", involved2)}";
            throw new InvalidOperationException(message + "  " + message2);
        }

        foreach (var type in sorted)
        {
            if (!allObjects.TryGetValue(type, out var obj))
                continue;

            var method = type.GetMethod("Init", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method != null && method.GetParameters().Length == 0)
                method.Invoke(obj, null);
        }
    }

    private void InstancesCreate()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var types = assembly.GetTypes();

        foreach (var type in types)
        {
            if (type.IsAbstract || type.IsInterface)
                continue;

            if (type.ContainsGenericParameters)  // пропускаем открытые дженерики
                continue;

            var attr = HasInjectableAttribute(type);
            if (attr == null || (attr.InstanceName != null && attr.InstanceName != Name))
                continue;

            var instance = Activator.CreateInstance(type, nonPublic: true);
            if (instance == null)
                continue;

            var typeToBind = attr.BindType ?? type;

            switch (attr.Type)
            {
                case InjectableType.Service:
                    _services[typeToBind] = instance;
                    break;
                case InjectableType.Repository:
                    _repositories[typeToBind] = instance;
                    break;
                case InjectableType.Controller:
                    _controllers[typeToBind] = instance;
                    break;
                case InjectableType.UseCase:
                    _usecases[typeToBind] = instance;
                    break;
                case InjectableType.Events:
                {
                    FillCoreEventFields(instance);
                    _events[typeToBind] = instance;
                    break;
                }
            }
        }
    }

    private InjectableAttribute? HasInjectableAttribute(Type type)
    {
        Type? currentType = type;
        while (currentType != null && currentType != typeof(object))
        {
            var attr = currentType.GetCustomAttribute<InjectableAttribute>(inherit: false);
            if (attr != null)
                return attr;

            currentType = currentType.BaseType;
        }

        return null;
    }

    private void FillCoreEventFields(object instance)
    {
        var fields = instance.GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (var field in fields)
        {
            if (field.GetValue(instance) != null)
                continue;

            var fieldType = field.FieldType;

            if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(CoreEvent<>))
            {
                var argType = fieldType.GetGenericArguments()[0];
                var concreteType = typeof(CoreEvent<>).MakeGenericType(argType);
                var obj = Activator.CreateInstance(concreteType);
                field.SetValue(instance, obj);
            }

            if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(CoreKeyedEvent<,>))
            {
                var args = fieldType.GetGenericArguments();
                var concreteType = typeof(CoreKeyedEvent<,>).MakeGenericType(args[0], args[1]);
                var obj = Activator.CreateInstance(concreteType);
                field.SetValue(instance, obj);
            }
        }
    }

    private void FieldsInject()
    {
        // 1. UseCases dependencies (_repositories & _events & _services & _usecases)
        var depsForUseCases = _repositories.Concat(_events).Concat(_services).Concat(_usecases)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        foreach (var usecase in _usecases.Values)
        {
            FieldsInject(usecase, depsForUseCases);
        }

        // 2. Service dependencies (_repositories & _events & _usecases & _services (temporary))
        var depsForServices = _repositories.Concat(_events).Concat(_usecases).Concat(_services)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        foreach (var service in _services.Values)
        {
            FieldsInject(service, depsForServices);
        }

        // 3. Controllers dependencies (_services & _repositories & _events & _usecases)
        var depsForControllers = depsForServices
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        foreach (var controller in _controllers.Values)
        {
            FieldsInject(controller, depsForControllers);
        }

        // 4. Repository dependencies (_repositories)
        var depsForRepositories  =  _repositories.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        foreach (var repo in _repositories.Values)
        {
            FieldsInject(repo, depsForRepositories);
        }
    }

    private void FieldsInject(object target, Dictionary<Type, object> availableDependencies)
    {
        var fields = target.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
        foreach (var field in fields)
        {
            var fieldType = field.FieldType;

            if (availableDependencies.TryGetValue(fieldType, out var dependency))
                field.SetValue(target, dependency);
            else if (IsGenericLogger(fieldType))
            {
                var logger = CreateGenericLogger(fieldType, target.GetType());
                field.SetValue(target, logger);
            }
            else if (fieldType == typeof(ILogger))
            {
                var logger = CreateLoggerForType(target.GetType());
                field.SetValue(target, logger);
            }
        }
    }

    private bool IsGenericLogger(Type fieldType)
    {
        return fieldType.IsGenericType &&
               fieldType.GetGenericTypeDefinition() == typeof(ILogger<>);
    }

    private object CreateGenericLogger(Type loggerType, Type targetType)
    {
        var categoryType = loggerType.GetGenericArguments()[0];
        return Activator.CreateInstance(typeof(Logger<>).MakeGenericType(categoryType), Logs.Factory)
               ?? throw new InvalidOperationException($"Failed to create logger for {categoryType.FullName}.");
    }
    private ILogger CreateLoggerForType(Type type) => Logs.Factory.CreateLogger(type);

    public T TryResolve<T>() where T : class => (T)TryResolve(typeof(T));

    public object TryResolve(Type type)
    {
        if (_repositories.TryGetValue(type, out var repo))
            return repo;
        if (_services.TryGetValue(type, out var service))
            return service;
        if (_controllers.TryGetValue(type, out var controller))
            return controller;
        if (_events.TryGetValue(type, out var _event))
            return _event;
        if (_usecases.TryGetValue(type, out var usecase))
            return usecase;

        throw new InvalidOperationException($"Instance of type {type.Name} is not registered.");
    }
}
