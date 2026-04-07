using UnityEngine;

[CreateAssetMenu(menuName = "Config/Bug/Worker")]
public class WorkerBugConfig : ScriptableObject
{
    [Header("Reproduction")]
    public int FoodToSplit = 2;
    public int SplitAmount = 2;

    [Header("Mutation")]
    public int MinColonySizeForMutation = 10;
    [Range(0f, 1f)]
    public float MutationChance = 0.1f;

    [Header("Movement")]
    public float MoveSpeed = 1f;
    public float RetargetInterval = 0.5f;
}