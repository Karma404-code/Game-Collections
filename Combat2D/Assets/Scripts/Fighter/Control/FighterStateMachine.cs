using UnityEngine;

public class FighterStateMachine : MonoBehaviour
{
    public FighterData data;
    public FighterState currentState;
    public Vector3 startPosition;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private AudioClip damageAudio;

    private RoundManager roundManager;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 velocity;
    private float moveInput;
    private float stateTimer;
    private bool hasJumped;
    private bool attackHitApplied;
    private bool isGrounded;

    private FighterStateMachine opponent;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        roundManager = FindAnyObjectByType<RoundManager>();

        ResetFighter(startPosition);
    }

    void Update()
    {
        CheckGrounded();

        if (isGrounded && velocity.y <= 0)
        {
            velocity.y = 0;
            if (currentState == FighterState.Jump)
                ChangeState(FighterState.Idle);
        }

        switch (currentState)
        {
            case FighterState.Jump:
                break;
        }

        FlipCheck();
    }

    void FixedUpdate()
    {
        velocity.y += Physics2D.gravity.y * data.gravityScale * Time.fixedDeltaTime;

        if (currentState == FighterState.Idle || currentState == FighterState.Run)
        {
            velocity.x = moveInput * data.moveSpeed;

            if (moveInput != 0 && currentState != FighterState.Run)
                ChangeState(FighterState.Run);
            else if (moveInput == 0 && currentState != FighterState.Idle)
                ChangeState(FighterState.Idle);
        }

        Vector2 newPos = rb.position + velocity * Time.fixedDeltaTime;
        ResolveFighterCollision(ref newPos);

        if (velocity.y < 0)
        {
            Vector2 checkPos = groundCheck != null ? groundCheck.position : rb.position + Vector2.down * 0.8f;
            float feetOffset = groundCheck != null ? rb.position.y - groundCheck.position.y : 0.8f;
            RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, 0.4f, groundLayer);
            if (hit.collider != null)
            {
                newPos.y = hit.point.y + feetOffset;
                velocity.y = 0;
                isGrounded = true;
                hasJumped = false;
                if (currentState == FighterState.Jump)
                    ChangeState(FighterState.Idle);
            }
        }

        rb.MovePosition(newPos);
    }

    void CheckGrounded()
    {
        Vector2 checkPos = groundCheck != null ? groundCheck.position : rb.position + Vector2.down * 0.8f;
        isGrounded = Physics2D.OverlapCircle(checkPos, 0.1f, groundLayer);
    }

    void ResolveFighterCollision(ref Vector2 newPos)
    {
        if (opponent == null)
        {
            var enemy = FindAnyObjectByType<FighterStateMachine>();
            if (enemy != this) opponent = enemy;
        }
        if (opponent == null) return;
        float combinedRadius = data.pushRadius + opponent.data.pushRadius;
        Vector2 toOpponent = newPos - opponent.rb.position;
        float dist = toOpponent.magnitude;
        if (dist < combinedRadius && dist > 0.001f)
        {
            float overlap = combinedRadius - dist;
            newPos += toOpponent.normalized * overlap;
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") && velocity.y <= 0)
        {
            isGrounded = true;
            hasJumped = false;
            velocity.y = 0;
        }
    }

    public void SetMoveInput(float input) => moveInput = input;

    public void ChangeState(FighterState newState)
    {
        ExitState(currentState);
        currentState = newState;
        EnterState(currentState);
    }

    void ExitState(FighterState state)
    {
        switch (state)
        {
            case FighterState.Jump:
                animator.SetBool("isJumping", false);
                break;
        }
    }

    void EnterState(FighterState state)
    {
        switch (state)
        {
            case FighterState.Idle:
                animator.SetBool("isRunning", false);
                break;
            case FighterState.Run:
                animator.SetBool("isRunning", true);
                break;
            case FighterState.Jump:
                velocity.y = data.jumpForce;
                animator.SetBool("isJumping", true);
                break;
            case FighterState.Attack:
                animator.SetTrigger("attack");
                break;
            case FighterState.Hurt:
                velocity = Vector2.zero;
                animator.SetTrigger("hurt");
                break;
            case FighterState.Dead:
                velocity = Vector2.zero;
                animator.SetTrigger("dead");
                break;
        }
    }

    void FlipCheck()
    {
        if (moveInput > 0 && !data.facingRight) Flip();
        else if (moveInput < 0 && data.facingRight) Flip();
    }

    void Flip()
    {
        data.facingRight = !data.facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void OnJump()
    {
        if (!hasJumped && isGrounded)
        {
            hasJumped = true;
            ChangeState(FighterState.Jump);
        }
    }

    public void OnAttack()
    {
        if (currentState == FighterState.Idle || currentState == FighterState.Run)
            ChangeState(FighterState.Attack);
    }

    public void OnAttackEnd()
    {
        if (currentState == FighterState.Attack)
            ChangeState(FighterState.Idle);
    }

    public void OnDeathEnd() { }

    public void TakeDamage(float damage)
    {
        if (currentState == FighterState.Dead) return;

        AudioSource.PlayClipAtPoint(damageAudio, transform.position, 3f);

        if (currentState == FighterState.Defend)
            damage *= 0.2f;

        data.currentHealth -= damage;

        if (data.currentHealth <= 0)
        {
            ChangeState(FighterState.Dead);
            roundManager.OnFighterDeath(this);
        }
        else
        {
            ChangeState(FighterState.Hurt);
        }
    }

    public void OnHurtEnd()
    {
        if (currentState == FighterState.Hurt)
            ChangeState(FighterState.Idle);
    }

    public void ResetFighter(Vector3 startPosition)
    {
        transform.position = startPosition;
        velocity = Vector2.zero;
        rb.simulated = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        data.currentHealth = data.maxHealth;
        hasJumped = false;
        isGrounded = false;
        moveInput = 0;
        stateTimer = 0;
        attackHitApplied = false;
        ChangeState(FighterState.Idle);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, 0.1f);
    }
}
