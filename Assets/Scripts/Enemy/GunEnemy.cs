using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunEnemy : Enemy, IEnemyAttack
{
    public float attackRange = 15f;
    private int attackDamage = 50;

    public Transform gunPoint;
    [SerializeField] private AudioClip shootSound;
    private AudioSource audioSource;
    float IEnemyAttack.AttackRange => attackRange;
    [SerializeField] private TrailRenderer bulletTrail;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void Attack(Transform target)
    {   
        audioSource.PlayOneShot(shootSound);
        // AI GENERATED
        // Look into specifics of the physics behind raycast
        Vector3 targetPosition = target.position + Vector3.up;
        Vector3 direction = targetPosition - gunPoint.position;

        RaycastHit hit;
        Vector3 targetPoint;

        if(Physics.Raycast(gunPoint.position, direction.normalized, out hit, attackRange))
        {
            IDamageable playerHealth = hit.collider.GetComponentInParent<IDamageable>();
            targetPoint = hit.point;
            
            if (playerHealth != null && hit.collider.transform.root == target.root)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
        // END AI GENERATION
        else
        {
            targetPoint = transform.position + (transform.forward * 2500);
        }
        TrailRenderer trail = Instantiate(bulletTrail, transform.position, Quaternion.identity);    //bullet trail
        StartCoroutine(SpawnTrail(trail, targetPoint));
    }

    private IEnumerator SpawnTrail(TrailRenderer Trail, Vector3 hit)
    {
        float time = 0;
        Vector3 startPosition = Trail.transform.position;

        while (time < .1)
        {
            Trail.transform.position = Vector3.Lerp(startPosition, hit, time);
            time += Time.deltaTime / Trail.time;

            yield return null;
        }
        Trail.transform.position = hit;

        Destroy(Trail.gameObject, Trail.time);
    }
}
