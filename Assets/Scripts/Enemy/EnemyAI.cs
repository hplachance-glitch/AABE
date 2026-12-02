using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private EnemyAwareness enemyAwareness;
    private Transform playersTransform;
    private NavMeshAgent enemyNavMeshAgent;
    private IEnemyAttack enemyAttack;

    private Enemy enemy;

    private float attackCooldown = 1.5f;
    private float attackDelay;
    private bool isAttackQueued;
    private float delayedAttackTime;
    private float nextAttackTime;
    private float stoppingDistance;

    [SerializeField] private bool isStationary = false;

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        enemyAwareness = GetComponent<EnemyAwareness>();
        playersTransform = FindAnyObjectByType<PlayerMove>().transform;
        enemyNavMeshAgent = GetComponent<NavMeshAgent>();
        enemyAttack = GetComponent<IEnemyAttack>();
        if (GetComponent<SwordEnemy>() != null)
        {
            stoppingDistance = 1;
            attackDelay = 0.1f;
        }
        else if (GetComponent<GunEnemy>() != null)
        {
            stoppingDistance = 3;
            attackDelay = 1f;
        }

        enemyNavMeshAgent.stoppingDistance = stoppingDistance;

    }

    private void Update()
    {
        bool attacking = enemy.IsAttacking();
        enemyNavMeshAgent.isStopped = attacking || isStationary;

        if (enemyAwareness.IsAggro)
        {

            // AI GENERATED
            if (!isStationary)
            {
                enemyNavMeshAgent.SetDestination(playersTransform.position);
            }
            else
            {
                // Face the player without moving
                Vector3 direction = playersTransform.position - transform.position;
                direction.y = 0;

                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
            }

            float distance = Vector3.Distance(transform.position, playersTransform.position);

            if (!isAttackQueued && distance <= enemyAttack.AttackRange && Time.time >= nextAttackTime)
            {
                enemy.PlayAttackAnimation();
                isAttackQueued = true;
                delayedAttackTime = Time.time + attackDelay;
                nextAttackTime = Time.time + attackCooldown;
            }

            if (isAttackQueued && Time.time >= delayedAttackTime)
            {
                enemyAttack.Attack(playersTransform);
                isAttackQueued = false;
            }
        }

        else
        {
            isAttackQueued = false;
            if (!isStationary)
            {
                enemyNavMeshAgent.SetDestination(transform.position);
            }
        } 
    }
    
}
