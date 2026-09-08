using UnityEngine;

public class HitDetector : MonoBehaviour
{
    [SerializeField] private Collider2D attackHitbox;
    [SerializeField] private LayerMask  enemyLayer;
    [SerializeField] private FighterStateMachine fsmSelf;
    [SerializeField] private float attackMultiplier = 1f;

    void Start()
    {
        attackHitbox.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!enabled) return;
        if (fsmSelf.currentState == FighterState.Dead) return;
        // if (other.gameObject.layer != LayerMask.NameToLayer("PlayerTwo")) return;
        var fsmEnemy = other.GetComponent<FighterStateMachine>();
        if (fsmEnemy != null) fsmEnemy.TakeDamage(fsmSelf.data.attackDamage * attackMultiplier);
    }

    public void EnableHitbox() => attackHitbox.enabled = true;
    public void DisableHitbox() => attackHitbox.enabled = false;

}
