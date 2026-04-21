// Author Oxe

namespace Spacecraft.Framework.SpaceDI.Event;

public class CoreEvent<T>
{
    private event Action<T>? _globalListeners;

    public void OnEvent(T evtEntity)
    {
        _globalListeners?.Invoke(evtEntity);
    }

    public void AddListener(Action<T> listener)
    {
        if (listener == null) return;
        _globalListeners += listener;
    }

    public void RemoveListener(Action<T> listener)
    {
        if (listener == null) return;
        _globalListeners -= listener;
    }
}
