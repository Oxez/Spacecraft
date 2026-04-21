// Author Oxe

using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Extensions.Logging;

namespace Spacecraft.Framework.SpaceDI.Log;

public static class Logs
{
    private static readonly string ApplicationName = Assembly.GetEntryAssembly()?.GetName().Name ?? "Spacecraft";
    private static readonly string LogDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        ApplicationName,
        "logs");

    public static string FilePath => Path.Combine(LogDirectory, "verbose-.log");
    public static SerilogLoggerFactory Factory { get; } = InitLogging();

    private static SerilogLoggerFactory InitLogging()
    {
        Directory.CreateDirectory(LogDirectory);

        var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.With<ShortContextEnricher>()
            .MinimumLevel.Verbose()
            .WriteTo.File(FilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                shared: true,
                outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {SourceContext} - {Message} {NewLine}{Exception}")
            .WriteTo.Debug(outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {ShortContext} - {Message} {NewLine}{Exception}")
            .CreateLogger();

        Serilog.Log.Logger = logger;
        return new SerilogLoggerFactory(logger);
    }

    public static Microsoft.Extensions.Logging.ILogger CreateLogger<T>() => Factory.CreateLogger<T>();

    public static Microsoft.Extensions.Logging.ILogger CreateLogger(Type type) => Factory.CreateLogger(type);

    public static Serilog.ILogger ForContext<T>() => Serilog.Log.ForContext<T>();

    public static Serilog.ILogger ForContext(string context) => Serilog.Log.ForContext(Constants.SourceContextPropertyName, context);

    private class ShortContextEnricher : ILogEventEnricher
    {
        private static readonly ConcurrentDictionary<string, LogEventProperty> Cache = new();

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            if (!logEvent.Properties.TryGetValue("SourceContext", out var ctx))
                return;

            var contextName = ctx.ToString().Trim('"');

            if (!Cache.TryGetValue(contextName, out var prop))
            {
                var shortName = GetShortClassName(contextName);
                prop = propertyFactory.CreateProperty("ShortContext", shortName);
                Cache[contextName] = prop;
            }

            logEvent.AddPropertyIfAbsent(prop);
        }


        private static string GetShortClassName(string fullClassName)
        {
            var lastDotIndex = fullClassName.LastIndexOf('.');
            return lastDotIndex >= 0 ? fullClassName.Substring(lastDotIndex + 1) : fullClassName;
        }
    }
}
