using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PredatorTargetProvider : CachedTargetProvider
{
    private readonly IWorldRegistry _registry;
    private readonly Transform _self;

    private List<Transform> _targets = new(10);

    public PredatorTargetProvider(IWorldRegistry registry, Transform self)
    {
        _registry = registry;
        _self = self;
    }

    public override void UpdateTarget()
    {
        _targets.Clear();
        _targets.AddRange(_registry.Predators.Select(x => x.transform));
        _targets.AddRange(_registry.Workers.Select(x => x.transform));
        _targets.AddRange(_registry.Resources.Select(x => x.transform));
        var resource = FindClosest(_targets);
        if (_target != null)
        {
            _target = resource.position;
            return;
        }

        _target = _self.position;
    }

    private Transform FindClosest(List<Transform> list)
    {
        var minDist = float.MaxValue;
        Transform closest = null;

        var selfPos = _self.position;

        for (var i = 0; i < list.Count; i++)
        {
            var item = list[i];

            if (item.transform == _self)
            {
                continue;
            }

            var dist = (item.transform.position - selfPos).sqrMagnitude;

            if (dist < minDist)
            {
                minDist = dist;
                closest = item;
            }
        }

        return closest;
    }
}