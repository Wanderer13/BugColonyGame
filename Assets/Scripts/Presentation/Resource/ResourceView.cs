using UnityEngine;
using Zenject;
using System;

public class ResourceView : MonoBehaviour, IPoolable
{
    private IWorldRegistry _registry;
    private Action _release;

    [Inject]
    public void Construct(IWorldRegistry registry)
    {
        _registry = registry;
    }

    public void Bind(Action release)
    {
        _release = release;
    }

    public void OnSpawned()
    {
        _registry.RegisterResource(this);
    }

    public void OnDespawned()
    {
        _registry.UnregisterResource(this);
        _release = null;
    }

    public void Consume(BaseBugView bug)
    {
        _release?.Invoke();
    }
}