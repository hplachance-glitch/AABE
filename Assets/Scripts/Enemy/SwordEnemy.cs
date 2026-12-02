
/** Defines the sword enemy's melee attack behavior.
Implements IEnemyAttack to provide an attack range and deal
damage to the player.
**/
using UnityEngine;

public class SwordEnemy : Enemy, IEnemyAttack
{
    // sets attack ranges and damage for sword enemy
    public float attackRange = 1f;
    private int attackDamage = 20;

    // Audio clip to play when attacking
    [SerializeField] private AudioClip swingSound;
    private AudioSource audioSource;

    // sets the interface attack range to that of the variable set
    float IEnemyAttack.AttackRange => attackRange;

    // retrieves the audiosource once awake
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // performs sword attack against target
    public void Attack(Transform target)
    {
        audioSource.PlayOneShot(swingSound);
        // gets the target's damagable compoent through interface and deals damage
        IDamageable playerHealth = target.GetComponent<IDamageable>();
        playerHealth.TakeDamage(attackDamage);
    }
}
