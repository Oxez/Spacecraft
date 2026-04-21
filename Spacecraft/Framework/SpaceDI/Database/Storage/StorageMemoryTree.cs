// Author Oxe

using System.Collections.Concurrent;
namespace Spacecraft.Framework.SpaceDI.Database.Storage;

public class StorageMemoryTree<K, K2, E> where K2 : notnull where K : notnull where E : class
{
    private readonly ConcurrentDictionary<K, E>           _inMemory;
    private readonly ConcurrentDictionary<K2, HashSet<E>> _secondaryIndex;
    private readonly Func<E, K>                           _getterId;
    private readonly Func<E, K2>                          _getterSecondaryId;

    public StorageMemoryTree(Func<E, K> getterId, Func<E, K2> getterSecondaryId)
    {
        _getterId = getterId;
        _getterSecondaryId = getterSecondaryId;
        _inMemory = new ConcurrentDictionary<K, E>();
        _secondaryIndex = new ConcurrentDictionary<K2, HashSet<E>>();
    }

    public K GetKey(E entity) => _getterId(entity);
    public K2 GetSecondaryKey(E entity) => _getterSecondaryId(entity);

    public void Add(E entity)
    {
        Remove(entity);

        var key = GetKey(entity);
        var key2 = GetSecondaryKey(entity);
        _inMemory[key] = entity;

        _secondaryIndex.AddOrUpdate(key2,
            _ => [entity],
            (_, set) => { set.Add(entity); return set; });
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
        var key = GetKey(entity);
        var key2 = GetSecondaryKey(entity);
        _inMemory.TryRemove(key, out _);

        if (_secondaryIndex.TryGetValue(key2, out var bag))
        {
            var filtered = bag.Where(e => !EqualityComparer<E>.Default.Equals(e, entity)).ToList();
            if (filtered.Count == 0)
                _secondaryIndex.TryRemove(key2, out _);
            else
                _secondaryIndex[key2] = [..filtered];
        }
    }

    public void Remove(IEnumerable<E> entities)
    {
        foreach (var entity in entities)
        {
            Remove(entity);
        }
    }

    public E? Get(K key)
    {
        _inMemory.TryGetValue(key, out var entity);
        return entity;
    }

    public IEnumerable<E> GetBySecondaryKey(K2 key2)
    {
        return _secondaryIndex.TryGetValue(key2, out var bag) ? bag : Enumerable.Empty<E>();
    }

    public IEnumerable<E> GetAll()
    {
        return _inMemory.Select(x => x.Value);
    }

    public IEnumerable<E> GetAllSecondary()
    {
        return _secondaryIndex.SelectMany(x => x.Value);
    }

    public void Clear()
    {
        _inMemory.Clear();
        _secondaryIndex.Clear();
    }

    public int Count()
    {
        return _inMemory.Count;
    }
}
