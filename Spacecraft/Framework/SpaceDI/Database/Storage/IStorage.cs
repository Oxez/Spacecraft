// Author Oxe

namespace Spacecraft.Framework.SpaceDI.Database.Storage;

public interface IStorage<K, E> where K : notnull where E : class
{
    K GetKey(E entity);
    void Add(E entity);
    void Add(IEnumerable<E> entities);
    void Remove(E entity);
    void Remove(IEnumerable<E> entities);
    IEnumerable<E> GetIf(Func<E, bool> predicate);
    E? Get(K key);
    E GetOrCreate(K key, E create);
    IEnumerable<E> GetAll();
    void Clear();
}
