using UnityEngine;

public class MoveToTargetStrategy : IMovementStrategy
{
    private readonly float _speed;

    public MoveToTargetStrategy(float speed)
    {
        _speed = speed;
    }

    public Vector3 GetNextMove(Vector3 current, Vector3 target)
    {
        Vector3 dir = target - current;

        if (dir.sqrMagnitude < 0.01f)
            return Vector3.zero;

        return dir.normalized * _speed;
    }
}