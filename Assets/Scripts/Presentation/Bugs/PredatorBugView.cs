using UnityEngine;
using Zenject;

public class PredatorBugView : BaseBugView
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
        _registry.RegisterPredator(this);
    }

    public override void OnDespawned()
    {
        _registry.UnregisterPredator(this);
        base.OnDespawned();
    }

    protected override void HandleCollision(Collider other)
    {
        if (other.TryGetComponent<BaseBugView>(out var otherBug))
        {
            Bug.EatResource();
            otherBug.Bug.Die();
            otherBug.OnDespawned();
            return;
        }

        if (other.TryGetComponent<ResourceView>(out var resource))
        {
            Bug.EatResource();
            resource.Consume(this);
        }
    }
}