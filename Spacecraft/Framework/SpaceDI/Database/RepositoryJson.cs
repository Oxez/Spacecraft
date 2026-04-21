// Author Oxe

using System.IO;
using System.Text.Json;
namespace Spacecraft.Framework.SpaceDI.Database;

public class RepositoryJson<K, E> : Repository<K, E> where K : notnull where E : class
{
    private readonly string _folderPath;
    private readonly JsonSerializerOptions _jsonOptions;

    public RepositoryJson(string folderPath, Func<E, K> getterId) : base(getterId)
    {
        _folderPath = Path.Combine(Directory.GetCurrentDirectory(), folderPath);
        _jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        if (!Directory.Exists(_folderPath))
            Directory.CreateDirectory(_folderPath);

        Initialize();
    }

    private void Initialize()
    {
        lock (_folderPath)
        {
            var entities = new List<E>();
            var files = Directory.GetFiles(_folderPath, "*.json");

            foreach (var file in files)
            {
                var jsonData = File.ReadAllText(file);
                var entity = JsonSerializer.Deserialize<E>(jsonData, _jsonOptions);
                if (entity != null)
                    entities.Add(entity);
            }

            Add(entities);
        }
    }

    public E GetOrCreate(K key, Func<E> creator)
    {
        var exist = Get(key);
        if (exist != null)
            return exist;

        var e = creator();
        Insert(e);
        return e;
    }

    private string GetFilePath(K key) => Path.Combine(_folderPath, $"{key}.json");

    public void Insert(IEnumerable<E> datas)
    {
        lock (_folderPath)
        {
            foreach (var entity in datas)
                Insert(entity);
        }
    }

    public void Insert(E data)
    {
        var key = GetKey(data);
        var filePath = GetFilePath(key);
        var jsonData = JsonSerializer.Serialize(data, _jsonOptions);

        lock (_folderPath)
        {
            File.WriteAllText(filePath, jsonData);
        }
        base.Insert(data);
    }

    public void Delete(IEnumerable<E> datas)
    {
        lock (_folderPath)
        {
            foreach (var data in datas)
                Delete(data);
        }
    }

    public void Delete(E data)
    {
        var key = GetKey(data);
        var filePath = GetFilePath(key);

        lock (_folderPath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
        base.Delete(data);
    }
}
