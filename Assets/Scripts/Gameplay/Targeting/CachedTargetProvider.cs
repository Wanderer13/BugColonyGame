using UnityEngine;

public abstract class CachedTargetProvider : ITargetProvider
{
    protected Vector3 _target;

    public Vector3 GetTargetPosition() => _target;

    public abstract void UpdateTarget();
}