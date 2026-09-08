using UnityEngine;

[System.Serializable]
public class FighterData: MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 10f;
    public float jumpForce = 5f;
    public float gravityScale = 3f;
    public float attackDamage = 10f;

    [Header("Push")]
    public float pushRadius = 1.2f;
    public float pushStrength = 5f;

    public float currentHealth;
    [HideInInspector] public bool facingRight = true;
}
