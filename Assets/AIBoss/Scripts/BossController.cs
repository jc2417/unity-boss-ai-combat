using UnityEngine;

public class BossController : MonoBehaviour
{
    // Enum State Machine
    private enum BossState
    {
        Idle,
        Chasing,
        Attack1,
        Attack2,
        Attack3,
        Enraged,
        Dead
    }

    // Tracks current boss state
    private BossState currentState = BossState.Idle;

    // Basic settings and editable fields
    public Transform player;
    public float chaseRange = 12f;
    public float attackRange = 3f;
    public float moveSpeed = 3f;
    public int maxHealth = 100;

    // Attack animation lengths
    public float attack1Duration = 1.0f;
    public float attack2Duration = 2.86f;
    public float attack3Duration = 1.0f;

    private int currentHealth;
    private float stateTimer;

    private Animator animator;

    private void Awake()
    {
        // Cache animator
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        // Initialise stats + start in idle state
        currentHealth = maxHealth;
        ChangeState(BossState.Idle);
    }

    private void Update()
    {
        // Ignores all further AI logic if dead
        if (currentState == BossState.Dead)
            return;

        stateTimer += Time.deltaTime;

        // Decide what to do based on currentState
        switch (currentState)
        {
            case BossState.Idle:
                HandleIdle();
                break;
            case BossState.Chasing:
                HandleChasing();
                break;
            case BossState.Attack1:
                HandleAttack1();
                break;
            case BossState.Attack2:
                HandleAttack2();
                break;
            case BossState.Attack3:
                HandleAttack3();
                break;
            case BossState.Enraged:
                HandleEnraged();
                break;
        }
    }

    // State handlers methods

    private void HandleIdle()
    {
        // Start chasing if player gets close
        if (PlayerInRange(chaseRange))
        {
            ChangeState(BossState.Chasing);
        }
    }

    private void HandleChasing()
    {
        // Returns to idle if player leaves range
        if (!PlayerInRange(chaseRange))
        {
            ChangeState(BossState.Idle);
            return;
        }

        if (PlayerInRange(attackRange))
        {
            // Chooses attack if in attack range
            int attackChoice = Random.Range(1, 3);
            switch (attackChoice)
            {
                case 1:
                    ChangeState(BossState.Attack1);
                    break;
                case 2:
                    ChangeState(BossState.Attack3);
                    break;
            }
            return;
        }
        MoveTowardsPlayer(moveSpeed);
    }

    // After attacks to either go back to chasing or enraged
    private void HandleAttack1()
    {
        if (stateTimer >= attack1Duration)
        {
            if (currentHealth <= maxHealth / 2)
                ChangeState(BossState.Enraged);
            else
                ChangeState(BossState.Chasing);
        }
    }

    private void HandleAttack2()
    {
        if (stateTimer >= attack2Duration)
        {
            if (currentHealth <= maxHealth / 2)
                ChangeState(BossState.Enraged);
            else
                ChangeState(BossState.Chasing);
        }
    }

    private void HandleAttack3()
    {
        if (stateTimer >= attack3Duration)
        {
            if (currentHealth <= maxHealth / 2)
                ChangeState(BossState.Enraged);
            else
                ChangeState(BossState.Chasing);
        }
    }

    private void HandleEnraged()
    {
        // Reverts to idle if player leaves range
        if (!PlayerInRange(chaseRange))
        {
            ChangeState(BossState.Idle);
            return;
        }

        if (PlayerInRange(attackRange))
        {
            // Enraged mode chooses stronger and more frequent attacks
            int attackChoice = Random.Range(1, 3);
            if (attackChoice == 1)
                ChangeState(BossState.Attack1);
            else
                ChangeState(BossState.Attack2);
            return;
        }
        // Also moves faster
        MoveTowardsPlayer(moveSpeed * 1.5f);
    }

    // Core state switching logic

    private void ChangeState(BossState newState)
    {
        currentState = newState;
        stateTimer = 0f;

         // Clear triggers to prevent refiring
        if (animator != null)
        {
            animator.ResetTrigger("Attack1");
            animator.ResetTrigger("Attack2");
            animator.ResetTrigger("Attack3");
            animator.ResetTrigger("Hit");
        }
        // Animations played depending on new state
        if (animator == null) return;

        switch (newState)
        {
            case BossState.Idle:
                animator.SetBool("IsMoving", false);
                animator.SetBool("InBattle", false);
                break;

            case BossState.Chasing:
                animator.SetBool("IsMoving", true);
                animator.SetBool("InBattle", true);
                break;

            case BossState.Attack1:
                animator.SetBool("IsMoving", false);
                animator.SetTrigger("Attack1");
                break;

            case BossState.Attack2:
                animator.SetBool("IsMoving", false);
                animator.SetTrigger("Attack2");
                break;

            case BossState.Attack3:
                animator.SetBool("IsMoving", false);
                animator.SetTrigger("Attack3");
                break;

            case BossState.Enraged:
                animator.SetBool("IsMoving", false);
                animator.SetBool("InBattle", true);
                break;

            case BossState.Dead:
                animator.SetBool("IsDead", true);
                animator.SetBool("IsMoving", false);
                animator.SetBool("InBattle", false);
                break;
        }
    }

    // Helper methods
    private bool PlayerInRange(float range)
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.position) <= range;
    }

    private void MoveTowardsPlayer(float speed)
    {
        if (player == null) return;
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        transform.position += direction * speed * Time.deltaTime;
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
    }

    // Public API methods
    public void TakeDamage(int amount)
    {
        if (currentState == BossState.Dead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);
        // Death at hp 0
        if (currentHealth <= 0)
        {
            Die();
            return;
        }
        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }
        // Transition to enraged at 50% health
        if (currentHealth <= maxHealth / 2 && currentState != BossState.Enraged)
        {
            ChangeState(BossState.Enraged);
        }
    }

    private void Die()
    {
        ChangeState(BossState.Dead);
        stateTimer = 0f;
    }
}
