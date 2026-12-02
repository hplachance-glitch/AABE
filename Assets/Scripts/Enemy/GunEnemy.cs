/**
Defines the gun enemy's ranged attack behavior using raycasting
to detect and damage the player. Provides visual and audio feedback
through bullet trails and gunshot sounds.
**/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunEnemy : Enemy, IEnemyAttack
{
    // sets the distance to attack and attack damage
    public float attackRange = 15f;
    private int attackDamage = 50;

    public LayerMask raycastLayerMask;

    // starting point of enemy shooting raycast
    public Transform gunPoint;

    // sets shooting audio
    [SerializeField] private AudioClip shootSound;
    private AudioSource audioSource;

    // sets the interfaces attack range to that declared in the above variable
    float IEnemyAttack.AttackRange => attackRange;

    [SerializeField] private TrailRenderer bulletTrail;

    // gets audio source once awake
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // performs gun attack on player
    public void Attack(Transform target)
    {   
        audioSource.PlayOneShot(shootSound);
        // AI Generated code help

        // aims above target's origin to account for height
        Vector3 targetPosition = target.position + Vector3.up;
        Vector3 direction = targetPosition - gunPoint.position;

        RaycastHit hit;
        Vector3 targetPoint;

        // cast a ray towards target to detect the first object hit (checks that raycast hits an object)
        if(Physics.Raycast(gunPoint.position, direction.normalized, out hit, attackRange, raycastLayerMask, QueryTriggerInteraction.Ignore))
        {
            // get the IDamagable from the hit object
            IDamageable playerHealth = hit.collider.GetComponentInParent<IDamageable>();
            // store the collision point as the bullet trail's destination
            targetPoint = hit.point;
            
            // verifies the object hit belongs to intended target (i.e. the player) before applying damage
            if (playerHealth != null && hit.collider.transform.root == target.root)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
        // END AI generation code help 

        else
        {
            // extend bullet trail if the raycast hits nothing
            targetPoint = gunPoint.position + direction.normalized * attackRange;
        }
        // creates visual of bullet's path
        TrailRenderer trail = Instantiate(bulletTrail, transform.position, Quaternion.identity);    //bullet trail
        StartCoroutine(SpawnTrail(trail, targetPoint));
    }

    // Animates the bullet trail towards destination and removes it
    private IEnumerator SpawnTrail(TrailRenderer Trail, Vector3 hit)
    {
        float time = 0;
        Vector3 startPosition = Trail.transform.position;

        // instantiate the trail's position toward the destination over successive frames
        while (time < .1)
        {
            Trail.transform.position = Vector3.Lerp(startPosition, hit, time);
            time += Time.deltaTime / Trail.time;

            yield return null;
        }

        // make sure trail reaches final destination before removing
        Trail.transform.position = hit;
        Destroy(Trail.gameObject, Trail.time);
    }
}
