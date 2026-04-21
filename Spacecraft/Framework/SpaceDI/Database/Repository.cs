// Author Oxe

using System.Diagnostics;
using Spacecraft.Framework.SpaceDI.Database.Storage;
namespace Spacecraft.Framework.SpaceDI.Database;

public class Repository<K, E> where K : notnull where E : class
{
    protected StorageMemory<K, E> _memoryCache { get; set; }
    private readonly Func<E, K> _getterId;

    public Repository(Func<E, K> getterId)
    {
        _getterId = getterId;
        _memoryCache = new StorageMemory<K, E>(getterId);
    }

    // public
    public int Count()
    {
        return _memoryCache.Count();
    }

    public E? Get(K key)
    {
        return _memoryCache.Get(key);
    }

    public E GetSafe(K key)
    {
        var v = Get(key);
        Debug.Assert(v != null);
        return v!;
    }

    public E GetOrCreate(E create)
    {
        return _memoryCache.GetOrCreate(GetKey(create), create);
    }

    public IEnumerable<E> GetAll()
    {
        return _memoryCache.GetAll();
    }

    public IEnumerable<E> GetIf(Func<E, bool> predicate)
    {
        return _memoryCache.GetIf(predicate);
    }

    public K GetKey(E entity)
    {
        return _memoryCache.GetKey(entity);
    }

    // protected
    protected void Add(E entity)
    {
        _memoryCache.Add(entity);
    }

    protected void Add(IEnumerable<E> entities)
    {
        _memoryCache.Add(entities);
    }

    protected void Remove(E entity)
    {
        _memoryCache.Remove(entity);
    }

    protected void Remove(IEnumerable<E> entities)
    {
        _memoryCache.Remove(entities);
    }

    protected void Clear()
    {
        _memoryCache.Clear();
    }

    //sql
    public void Insert(IEnumerable<E> datas, bool useSql = true)
    {
        Add(datas);
    }

    public void Insert(E data, bool useSql = true)
    {
        if (data == null) return;
        Add(data);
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
