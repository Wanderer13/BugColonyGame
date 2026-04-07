using UnityEngine;

public interface IMovementStrategy
{
    Vector3 GetNextMove(Vector3 current, Vector3 target);
}