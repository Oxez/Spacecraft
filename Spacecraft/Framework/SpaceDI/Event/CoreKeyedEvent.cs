// Author Oxe

namespace Spacecraft.Framework.SpaceDI.Event;

public class CoreKeyedEvent<T, K> where K : notnull
{
    private event    Action<T>?                     _globalListeners;
    private readonly Dictionary<K, List<Action<T>>> _keyedListeners = new();

    public void OnEvent(Func<T, K>? selector, T evt)
    {
        if (evt == null) return;
        _globalListeners?.Invoke(evt);
        if (selector == null) return;
        if (_keyedListeners.TryGetValue(selector(evt), out var list))
        {
            foreach (var listener in list)
                listener.Invoke(evt);
        }
    }

    public void OnEvent(T evt) => OnEvent(null, evt);

    public void AddListener(K key, Action<T> listener)
    {
        if (listener == null) return;

        if (!_keyedListeners.TryGetValue(key, out var list))
            _keyedListeners[key] = list = new();

        list.Add(listener);
    }

    public void AddListener(Action<T> listener)
    {
        if (listener != null)
            _globalListeners += listener;
    }

    public void RemoveListener(K key, Action<T> listener)
    {
        if (listener == null) return;

        if (_keyedListeners.TryGetValue(key, out var list))
        {
            list.Remove(listener);
            if (list.Count == 0)
                _keyedListeners.Remove(key);
        }
    }

    public void RemoveListener(Action<T> listener)
    {
        if (listener != null)
            _globalListeners -= listener;
    }
}
