// Author Oxe

using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Spacecraft.Core.CommandConsole.Domain;
using Spacecraft.Framework.SpaceDI.Attr;

namespace Spacecraft.Core.CommandConsole.Application;

[Injectable(InjectableType.Service)]
public sealed class StationSnapshotPersistenceService
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ILogger<StationSnapshotPersistenceService> _logger = null!;

    private static string SnapshotDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Spacecraft",
        "snapshots");

    private static string SnapshotFilePath => Path.Combine(SnapshotDirectory, "latest.json");
    private static string ArchiveFilePath => Path.Combine(SnapshotDirectory, "mission-archive.json");

    public string SnapshotPath => SnapshotFilePath;
    public string ArchivePath => ArchiveFilePath;

    public void Save(StationSnapshot snapshot)
    {
        Directory.CreateDirectory(SnapshotDirectory);
        File.WriteAllText(SnapshotFilePath, JsonSerializer.Serialize(snapshot, _jsonOptions));
        _logger.LogInformation("Snapshot saved to {SnapshotPath}", SnapshotFilePath);
    }

    public StationSnapshot? LoadLatest()
    {
        if (!File.Exists(SnapshotFilePath))
            return null;

        var json = File.ReadAllText(SnapshotFilePath);
        var snapshot = JsonSerializer.Deserialize<StationSnapshot>(json, _jsonOptions);
        if (snapshot == null)
            return null;

        _logger.LogInformation("Snapshot loaded from {SnapshotPath}", SnapshotFilePath);
        return snapshot;
    }

    public string SaveArchive(MissionArchive archive)
    {
        Directory.CreateDirectory(SnapshotDirectory);
        File.WriteAllText(ArchiveFilePath, JsonSerializer.Serialize(archive, _jsonOptions));
        _logger.LogInformation("Mission archive saved to {ArchivePath}", ArchiveFilePath);
        return ArchiveFilePath;
    }

    public MissionArchive? LoadArchive()
    {
        if (!File.Exists(ArchiveFilePath))
            return null;

        var json = File.ReadAllText(ArchiveFilePath);
        var archive = JsonSerializer.Deserialize<MissionArchive>(json, _jsonOptions);
        if (archive == null)
            return null;

        _logger.LogInformation("Mission archive loaded from {ArchivePath}", ArchiveFilePath);
        return archive;
    }
}
