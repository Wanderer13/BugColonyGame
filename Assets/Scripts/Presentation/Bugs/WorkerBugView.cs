using UnityEngine;
using Zenject;

public class WorkerBugView : BaseBugView
{
    private IWorldRegistry _registry;

    [Inject]
    public void Construct(IWorldRegistry registry)
    {
        _registry = registry;
    }

    public override void OnSpawned()
    {
        base.OnSpawned();
        _registry.RegisterWorker(this);
    }

    public override void OnDespawned()
    {
        _registry.UnregisterWorker(this);
        base.OnDespawned();
    }

    protected override void HandleCollision(Collider other)
    {
        if (other.TryGetComponent<ResourceView>(out var resource))
        {
            Bug.EatResource();
            resource.Consume(this);
        }
    }
}