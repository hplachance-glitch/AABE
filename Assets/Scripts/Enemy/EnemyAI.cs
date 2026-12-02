/**
Controls enemy movement and attack behavior based on player awareness,
distance, and attack type. Coordinates NavMesh navigation, attack
animations, and cooldowns while supporting both mobile and stationary
enemies through the IEnemyAttack interface.
**/
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private EnemyAwareness enemyAwareness;
    private Transform playersTransform;
    private NavMeshAgent enemyNavMeshAgent;
    private IEnemyAttack enemyAttack;

    private Enemy enemy;

    // minimum time between consecutive attacks
    private float attackCooldown = 1.5f;

    // delay for animation 
    private float attackDelay;

    // tracks whether an attack is scheduled but has not yet been executed
    private bool isAttackQueued;
    private float delayedAttackTime;
    private float nextAttackTime;

    // distance from the player at which the enemy stops advancing.
    private float stoppingDistance;

    // allows enemies to attack without moving
    [SerializeField] private bool isStationary = false;

    private void Start()
    {
        // get all compoents 
        enemy = GetComponent<Enemy>();
        enemyAwareness = GetComponent<EnemyAwareness>();
        playersTransform = FindAnyObjectByType<PlayerMove>().transform;
        enemyNavMeshAgent = GetComponent<NavMeshAgent>();
        enemyAttack = GetComponent<IEnemyAttack>();

        // sets delays and stopping distances based on enemy type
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
        // prevent moving during attack animation or if set to be stationary
        bool attacking = enemy.IsAttacking();
        enemyNavMeshAgent.isStopped = attacking || isStationary;

        // only pursue and attack the player after detection
        if (enemyAwareness.IsAggro)
        {

            // AI GENERATED but understood
            // sets destination towards to player if not stationary
            if (!isStationary)
            {
                enemyNavMeshAgent.SetDestination(playersTransform.position);
            }
            else
            {
                // face the player without moving
                Vector3 direction = playersTransform.position - transform.position;
                direction.y = 0;

                // avoids calculating rotation from an non-zero direction
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
            }
            // END AI GENERATION

            // calculate current distance to determine attack eligibility
            float distance = Vector3.Distance(transform.position, playersTransform.position);

            // instintantiate an attack if player is within range and attack cooldown expired
            if (!isAttackQueued && distance <= enemyAttack.AttackRange && Time.time >= nextAttackTime)
            {
                enemy.PlayAttackAnimation();
                isAttackQueued = true;
                delayedAttackTime = Time.time + attackDelay;
                nextAttackTime = Time.time + attackCooldown;
            }

            // execute queued attack once animation delay has run through
            if (isAttackQueued && Time.time >= delayedAttackTime)
            {
                enemyAttack.Attack(playersTransform);
                isAttackQueued = false;
            }
        }

        // sets the destination to the enemies existing position if it is stationary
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
