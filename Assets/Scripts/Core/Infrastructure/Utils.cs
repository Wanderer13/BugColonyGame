using UnityEngine;

public static class Utils
{
    public static Vector3 GetRandomPointOnPlane(float scale = 10f)
    {
        return new Vector3(Random.Range(-1f, 1f) * scale, 0, Random.Range(-1f, 1f) * scale);
    }
}