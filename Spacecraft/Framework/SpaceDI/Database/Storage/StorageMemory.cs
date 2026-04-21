// Author Oxe

using System.Collections.Concurrent;
namespace Spacecraft.Framework.SpaceDI.Database.Storage;

public class StorageMemory<K, E> : IStorage<K, E> where K : notnull where E : class
{
    private readonly ConcurrentDictionary<K, E> _inMemory;
    private readonly Func<E, K>                 _getterId;

    public StorageMemory(Func<E, K> getterId)
    {
        _getterId = getterId;
        _inMemory = new ConcurrentDictionary<K, E>();
    }

    public K GetKey(E entity)
    {
        return _getterId(entity);
    }

    public void Add(E entity)
    {
        _inMemory[GetKey(entity)] = entity;
    }

    public void Add(IEnumerable<E> entities)
    {
        foreach (var entity in entities)
        {
            Add(entity);
        }
    }

    public void Remove(E entity)
    {
        _inMemory.TryRemove(GetKey(entity), out _);
    }

    public void Remove(IEnumerable<E> entities)
    {
        foreach (var entity in entities)
        {
            Remove(entity);
        }
    }

    public IEnumerable<E> GetIf(Func<E, bool> predicate)
    {
        return _inMemory.Select(x => x.Value).Where(predicate);
    }

    public Dictionary<K, E> GetMapIf(Func<E, bool> filter)
    {
        var map = new Dictionary<K, E>();
        var filteredList = GetIf(filter);
        foreach (var entity in filteredList)
        {
            map[GetKey(entity)] = entity;
        }
        return map;
    }

    public E? Get(K key)
    {
        _inMemory.TryGetValue(key, out var entity);
        return entity;
    }

    public E GetOrCreate(K key, E create)
    {
        var entity = Get(key);
        if (entity == null)
        {
            entity = create;
            Add(entity);
        }
        return entity;
    }

    public IEnumerable<E> GetAll()
    {
        return _inMemory.Select(x => x.Value);
    }

    public bool ContainsKey(K key)
    {
        return _inMemory.ContainsKey(key);
    }

    public ConcurrentDictionary<K, E> GetMapAll()
    {
        return _inMemory;
    }

    public void Clear()
    {
        _inMemory.Clear();
    }

    public int Count()
    {
        return _inMemory.Count;
    }
}
