
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class Gun : MonoBehaviour

{

    public float range = 20f;
    public float fireRate;

    public int bigDamage = 2;

    public int smallDamage = 1;
    public float gunshotradius = 20f;
    [SerializeField] private TrailRenderer bulletTrail;

    public ViewmodelAnimation viewmodelAnimation;

    public LayerMask raycastLayerMask;

    public LayerMask EnemyLayerMask;

    public EnemyManager enemyManager;

    private float nextTimeToFire;
    private float fireCount = 0;

    public AudioSource gunshotSound;
    public AudioSource reload1Sound;
    public AudioSource reload2Sound;
    public AudioSource reload3Sound;

    public float reloadTime = 2f;
    private bool isReloading = false;
    private float reloadEndTime;

    // TO BE IMPLEMENTED RELOAD ANIM
    //public Animator reloadAnimation;

    void Update()
    {
        if (isReloading && Time.time >= reloadEndTime)
        {
            isReloading = false;
            reload2Sound.Play();
        }

        if (Mouse.current != null &&

            Mouse.current.leftButton.wasPressedThisFrame &&

            Time.time > nextTimeToFire && !isReloading)

        {
            Fire();
        }
    }

    void Fire()

    {      
        fireCount++;
        viewmodelAnimation.PlayShootAnimation();
        // simulate gun shot
        Collider[] enemyColliders;
        enemyColliders = Physics.OverlapSphere(transform.position, gunshotradius, EnemyLayerMask);

        // alert enemies from sound
        foreach (var enemyCollider in enemyColliders)
        {
            EnemyAwareness awareness = enemyCollider.GetComponentInParent<EnemyAwareness>();
            if (awareness != null)
            {
                awareness.IsAggro = true;
            }
        }

        //Gun shot pow pow powww
        gunshotSound.Stop();
        gunshotSound.Play();
        //damage enemies

        RaycastHit hit;
        Vector3 targetPoint;
            
        if(Physics.Raycast(transform.position, transform.forward, out hit, range, raycastLayerMask))
        {  
            IDamageable damageable = hit.collider.GetComponentInParent<Enemy>();

            targetPoint = hit.point;

            if(damageable != null)
            {

                float dist = hit.distance;

                if (dist > range * 0.5f)
                {
                    damageable.TakeDamage(smallDamage);
                }

                else
                {
                    damageable.TakeDamage(bigDamage);
                }
            }
        }
        else
        {
            targetPoint = transform.position + (transform.forward * 2500);
        }
        TrailRenderer trail = Instantiate(bulletTrail, transform.position, Quaternion.identity);    //bullet trail
        StartCoroutine(SpawnTrail(trail, targetPoint));

        //reset timer
        nextTimeToFire = Time.time + fireRate;

        if (fireCount == 12)
        {
            Reload();
        }
    }

    void Reload()
{
    isReloading = true;
    reloadEndTime = Time.time + reloadTime;
    
    viewmodelAnimation.PlayReloadAnimation();
    reload1Sound.Play();
    reload3Sound.PlayDelayed(0.75f);

    fireCount = 0;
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