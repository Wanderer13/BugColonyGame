using UnityEngine;
using System;

public abstract class BaseBugView : MonoBehaviour, IPoolable
{
    public Bug Bug { get; private set; }

    protected IMovementStrategy _movement;
    protected ITargetProvider _targetProvider;

    private Action _release;
    private float _retargetInterval;
    private float _retargetTimer;

    public void Bind(
        Bug bug,
        Action release,
        IMovementStrategy movement,
        ITargetProvider targetProvider,
        float retargetInterval)
    {
        Bug = bug;
        _release = release;
        _movement = movement;
        _targetProvider = targetProvider;
        _retargetInterval = retargetInterval;

        Bug.Died += OnBugDied;
    }

    public virtual void OnSpawned()
    {
        _retargetTimer = 0f;
        _targetProvider?.UpdateTarget();
    }

    public virtual void OnDespawned()
    {
        Bug.Died -= OnBugDied;
        _release = null;
    }

    protected abstract void HandleCollision(Collider other);

    private void OnBugDied(Bug bug)
    {
        _release?.Invoke();
    }

    private void Update()
    {
        if (_movement == null || _targetProvider == null)
        {
            return;
        }

        _retargetTimer += Time.deltaTime;
        if (_retargetTimer >= _retargetInterval)
        {
            _retargetTimer = 0f;
            _targetProvider.UpdateTarget();
        }

        transform.position +=
            _movement.GetNextMove(transform.position, _targetProvider.GetTargetPosition()) * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleCollision(other);
    }
}