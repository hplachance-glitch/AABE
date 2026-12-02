/**
Manages shared enemy behavior, including health, damage,
directional sprite animations, and death. Implements IDamageable
to allow enemies to receive damage and provides animation controls
for the enemy AI.
**/
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{

    // sets enemy manager, health, and animation controls
    public EnemyManager enemyManager;
    private int enemeyHealth = 2;

    private Animator spriteAnim;
    private AlignToPlayer alignToPlayer;

    // prefab that spawns at enemy position when it dies
    [SerializeField] private GameObject Corpse;

    public bool IsDead = false;

    // visual feedback when enemy takes damage
    public GameObject Blood;

    private void Start()
    {
        // gets components for tracing directional sprites and tracking enemies
        spriteAnim = GetComponentInChildren<Animator>();
        alignToPlayer = GetComponentInChildren<AlignToPlayer>();
        enemyManager = FindAnyObjectByType<EnemyManager>();

        // assigns health of enemy based on type
        if (GetComponent<SwordEnemy>() != null)
        {
            enemeyHealth = 3;
        }
        else if (GetComponent<GunEnemy>() != null)
        {
            enemeyHealth = 2;
        }
    }

    //update animator with directional sprite index
    void Update()
    {
        spriteAnim.SetFloat("spriteRot", alignToPlayer.lastIndex);
    }

    // triggers enemy attack animation
    public void PlayAttackAnimation()
    {
        spriteAnim.SetTrigger("attack");
    }

    // updates the walking animation according to movement state
    public void SetWalking(bool isWalking)
    {
        spriteAnim.SetBool("isWalking", isWalking);
    }

    // checks whether enemy is currently playing attack animation 
    public bool IsAttacking()
    {
        return spriteAnim.GetCurrentAnimatorStateInfo(0).IsName("Attack");
    }

    // handles if enemy is damaged by the player
    public void TakeDamage(int damage)
    {
        // instantiates visual feedback damage and subtracts damage from overall health
        Instantiate(Blood, transform.position, Quaternion.identity);
        enemeyHealth -= damage;

        // handles enemy death, leaves behind corpse prefab
        if(enemeyHealth <= 0)
        {
            enemyManager.RemoveEnemy(this);
            Instantiate(Corpse, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
