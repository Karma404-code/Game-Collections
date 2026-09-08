using UnityEngine;

[CreateAssetMenu(fileName = "AIProfile", menuName = "Scriptable Objects/AIProfile")]
public class AIProfile : ScriptableObject
{
    public float reactionTime = 0.5f;
    public float attackChance = 0.6f;
    public float jumpChance = 0.3f;
    public float attackRange = 7f;
    public float retreatRange = 8f;
}
