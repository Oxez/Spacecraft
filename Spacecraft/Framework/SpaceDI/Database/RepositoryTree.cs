// Author Oxe

using Spacecraft.Framework.SpaceDI.Attr;
using Spacecraft.Framework.SpaceDI.Database.Storage;
namespace Spacecraft.Framework.SpaceDI.Database;

public class RepositoryTree<K, K2, E> where K : notnull where K2 : notnull where E : class
{
    protected StorageMemoryTree<K, K2, E> _memoryCache { get; set; }
    private readonly bool _cacheEnabled;
    [InitIgnoreNull]
    private readonly Func<E, K> _getterId;
    [InitIgnoreNull]
    private readonly Func<E, K2> _getterSecondaryId;

    public RepositoryTree(Func<E, K> getterId, Func<E, K2> getterSecondaryId, bool cacheEnabled = true)
    {
        _getterId = getterId;
        _getterSecondaryId = getterSecondaryId;
        _cacheEnabled = cacheEnabled;
        _memoryCache = new StorageMemoryTree<K, K2, E>(getterId, getterSecondaryId);
    }

    public K GetKey(E entity)
    {
        return _getterId(entity);
    }

    public int Count() => _memoryCache.Count();

    public E? Get(K key) => _memoryCache.Get(key);
    public IEnumerable<E> GetBySecondaryKey(K2 key2) => _memoryCache.GetBySecondaryKey(key2);
    public IEnumerable<E> GetAll() => _memoryCache.GetAll();
    public IEnumerable<E> GetAllSecondary() => _memoryCache.GetAllSecondary();

    protected void Add(E entity)
    {
        if (entity == null) return;
        if (_cacheEnabled)
            _memoryCache.Add(entity);
    }

    protected void Add(IEnumerable<E> entities)
    {
        if (_cacheEnabled)
            _memoryCache.Add(entities);
    }

    protected void Remove(E entity)
    {
        if (entity == null) return;
        if (_cacheEnabled)
            _memoryCache.Remove(entity);
    }

    protected void Remove(IEnumerable<E> entities)
    {
        if (_cacheEnabled)
            _memoryCache.Remove(entities);
    }

    protected void Clear()
    {
        if (_cacheEnabled)
            _memoryCache.Clear();
    }

    //sql
    public void Update(IEnumerable<E> datas, bool useSql = true)
    {
        Add(datas);
    }

    public void Update(E data, bool useSql = true)
    {
        if (data == null) return;
        Add(data);
    }

    public void Insert(IEnumerable<E> datas, bool useSql = true)
    {
        Add(datas);
    }

    public void AddToMemory(E data)
    {
        Add(data);
    }

    public void AddToMemory(IEnumerable<E> data)
    {
        Add(data);
    }

    public void Insert(E data, bool useSql = true)
    {
        if (data == null) return;
        Add(data);
    }

    public void Delete(K key, bool useSql = true)
    {
        var entity = Get(key);
        if (entity != null)
            Delete(entity, useSql);
    }

    public void Delete(E data, bool useSql = true)
    {
        if (data == null) return;
        Remove(data);
    }

    public void Delete(IEnumerable<E> datas, bool useSql = true)
    {
        Remove(datas);
    }
}
