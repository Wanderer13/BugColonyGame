using UnityEngine;
using System.Linq;

public class WorkerTargetProvider : CachedTargetProvider
{
    private readonly IWorldRegistry _registry;
    private readonly Transform _self;

    public WorkerTargetProvider(IWorldRegistry registry, Transform self)
    {
        _registry = registry;
        _self = self;
    }

    public override void UpdateTarget()
    {
        var nearest = _registry.Resources
            .OrderBy(r => Vector3.Distance(_self.position, r.transform.position))
            .FirstOrDefault();

        _target = nearest != null
            ? nearest.transform.position
            : _self.position;
    }
}