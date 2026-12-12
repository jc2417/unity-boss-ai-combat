using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 10;
    public float attackRange = 1.5f;
    public LayerMask enemyLayers;
    public Transform attackPoint;

    void Update()
    {
        // Left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            DoAttack();
        }
    }

    void DoAttack()
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("PlayerAttack: No attackPoint assigned!");
            return;
        }

        // Detects enemies in a sphere
        Collider[] hitEnemies = Physics.OverlapSphere(
            attackPoint.position,
            attackRange,
            enemyLayers
        );
        // Applies damage to bosses hit
        foreach (Collider enemy in hitEnemies)
        {
            BossController boss = enemy.GetComponentInParent<BossController>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                Debug.Log("Hit boss for " + damage + " damage!");
            }
        }

        if (hitEnemies.Length == 0)
        {
            Debug.Log("Attack swung, but hit nothing.");
        }
    }

    // Visual debug gizmo
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
