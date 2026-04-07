using UnityEngine;

[CreateAssetMenu(menuName = "Config/Bug/Predator")]
public class PredatorBugConfig : ScriptableObject
{
    [Header("Lifecycle")]
    public float Lifetime = 10f;

    [Header("Reproduction")]
    public int FoodToSplit = 3;
    public int SplitAmount = 2;

    [Header("Movement")]
    public float MoveSpeed = 2f;
    public float RetargetInterval = 0.3f;
}