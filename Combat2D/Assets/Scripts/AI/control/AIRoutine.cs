using UnityEngine;

public class AIRoutine : MonoBehaviour
{
    [SerializeField] private AIProfile profile;
    [SerializeField] private FighterStateMachine self;
    [SerializeField] private FighterStateMachine opponent;

    private float decisionTimer;
    private float actionTimer;

    void Start()
    {
        if (self == null) self = GetComponent<FighterStateMachine>();
    }

    void Update()
    {
        if (self.currentState == FighterState.Dead) return;
        if (!GameManager.Instance.CanAct) return;

        decisionTimer -= Time.deltaTime;
        actionTimer -= Time.deltaTime;

        if (decisionTimer <= 0)
        {
            decisionTimer = profile.reactionTime;
            MakeDecision();
        }
    }

    private void MakeDecision()
    {
        float dist = Vector2.Distance(self.transform.position, opponent.transform.position);
        float distanceX = opponent.transform.position.x - self.transform.position.x;
        float dirSign = Mathf.Sign(distanceX);

        bool facingOpponent = Mathf.Sign(self.data.facingRight ? 1 : -1) == Mathf.Sign(distanceX);

        // Debug.Log($"dist: {dist} and profile.attackRange {profile.attackRange}");
        if (dist < profile.attackRange)
        {
            self.SetMoveInput(0);
        }
        else
        {
            self.SetMoveInput(dirSign > 0 ? 1 : -1);
        }

        if (!facingOpponent && dist < profile.retreatRange) return;

        if (dist < profile.attackRange)
        {
            if (Random.value < profile.attackChance && actionTimer <= 0)
            {
                self.OnAttack();
                actionTimer = 0.5f;
            }
        } else if (Random.value < profile.jumpChance)
        {
                self.OnJump();
        }
        else if (dist < profile.retreatRange) {
            if (Random.value < 0.1 && actionTimer <=0)
            {
                self.SetMoveInput(dirSign > 0 ? -1 : 1);
                actionTimer = 0.5f;
            }
        }
    }
}
