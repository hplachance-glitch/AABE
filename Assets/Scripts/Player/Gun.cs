
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using TMPro;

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
    public int ammo = 0;
    public TMP_Text ammoText;

    public AudioSource gunshotSound;
    public AudioSource reload1Sound;
    public AudioSource reload2Sound;
    public AudioSource reload3Sound;

    public float reloadTime = 2f;
    private bool isReloading = false;
    private float reloadEndTime;

    void Start()
    {
        ammoText.text = ammo + "/12";
    }
    void Update()
    {
        if (isReloading && Time.time >= reloadEndTime)
        {
            isReloading = false;
            reload2Sound.Play();
            ammo = 12;
            UpdateAmmoText();
        }

        if (Mouse.current != null &&

            Mouse.current.leftButton.wasPressedThisFrame &&

            Time.time > nextTimeToFire && !isReloading)

        {
            Fire();
        }

        if (!isReloading && ammo == 0 )
        {
            Reload();
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame && !isReloading)
        {
            Reload(); 
        }
    }

    void Fire()

    {     
        if (ammo != 0)
        {
        ammo--;
        viewmodelAnimation.PlayShootAnimation();
        UpdateAmmoText();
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
        }
    }

    void Reload()
{
    isReloading = true;
    reloadEndTime = Time.time + reloadTime;
    
    viewmodelAnimation.PlayReloadAnimation();
    reload1Sound.Play();
    reload3Sound.PlayDelayed(0.75f);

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

    void UpdateAmmoText()
    {
        ammoText.text = ammo + "/12";
    }

}