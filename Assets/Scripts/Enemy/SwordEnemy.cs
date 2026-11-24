using UnityEngine;

public class SwordEnemy : Enemy, IEnemyAttack
{
    public float attackRange = 1f;
    private int attackDamage = 20;

    [SerializeField] private AudioClip swingSound;
    private AudioSource audioSource;

    float IEnemyAttack.AttackRange => attackRange;

        void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Attack(Transform target)
    {
        audioSource.PlayOneShot(swingSound);
        IDamageable playerHealth = target.GetComponent<IDamageable>();
        playerHealth.TakeDamage(attackDamage);
    }
}
