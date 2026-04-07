using UnityEngine;

public interface ITargetProvider
{
    Vector3 GetTargetPosition();
    void UpdateTarget();
}