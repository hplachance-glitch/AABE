/**
Manages the player's shooting and reloading mechanics, including
ammunition, fire rate, distance-based damage, and weapon animations.
Uses raycasting to detect hits, alerts nearby enemies through gunshot
noise, and provides visual and audio feedback during combat.
**/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using TMPro;

public class Gun : MonoBehaviour
{
    // sets gun range, fire rate, and damages
    public float range = 20f;
    public float fireRate;

    public int bigDamage = 2;
    public int smallDamage = 1;

    // sets radius
    public float gunshotradius = 20f;
    [SerializeField] private TrailRenderer bulletTrail;

    public ViewmodelAnimation viewmodelAnimation;

    // determines what object layers can be hit by gun raycast
    public LayerMask raycastLayerMask;
    public LayerMask EnemyLayerMask;

    public EnemyManager enemyManager;

    // time checking for earliest time player can fire another shot
    private float nextTimeToFire;

    // sets ammo 
    public int ammo = 0;
    public TMP_Text ammoText;

    // audio for gun 
    public AudioSource gunshotSound;
    public AudioSource reload1Sound;
    public AudioSource reload2Sound;
    public AudioSource reload3Sound;

    // handles and tracks reload process
    public float reloadTime = 2f;
    private bool isReloading = false;
    private float reloadEndTime;

    // sets ammo amount and displays
    void Start()
    {
        ammoText.text = ammo + "/12";
    }
    void Update()
    {
        // complete the reload once duration has elaspsed, restore ammo and play final reload sound
        if (isReloading && Time.time >= reloadEndTime)
        {
            isReloading = false;
            reload2Sound.Play();
            ammo = 12;
            UpdateAmmoText();
        }

        // allows shooting when mouse is pressed and fire rate cooldown has finished
        if (Mouse.current != null &&

            Mouse.current.leftButton.wasPressedThisFrame &&

            Time.time > nextTimeToFire && !isReloading)

        {
            Fire();
        }

        // automatic reload and reload if r key pressed
        if (!isReloading && ammo == 0 )
        {
            Reload();
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame && !isReloading)
        {
            Reload(); 
        }
    }

    // executes gunshot when ammo available
    void Fire()

    {     
        if (ammo != 0)
        {
            // updates ammo and plays animation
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

            // Gun shot sound
            gunshotSound.Stop();
            gunshotSound.Play();

            RaycastHit hit;
            Vector3 targetPoint;
                
            // casts raycast in direction gun facing, detects first object hit
            if(Physics.Raycast(transform.position, transform.forward, out hit, range, raycastLayerMask, QueryTriggerInteraction.Ignore))
            {  
                // gets idamagable component from raycast target
                IDamageable damageable = hit.collider.GetComponentInParent<Enemy>();

                // saves collision point as bullet trail destination
                targetPoint = hit.point;

                if(damageable != null)
                {
                    float dist = hit.distance;

                    // reduces damage taken based on radius from player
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

            // extend bullet trail if no object hit
            else
            {
                targetPoint = transform.position + (transform.forward * 2500);
            }

            // create trail visual
            TrailRenderer trail = Instantiate(bulletTrail, transform.position, Quaternion.identity);    //bullet trail
            StartCoroutine(SpawnTrail(trail, targetPoint));

            // reset timer
            nextTimeToFire = Time.time + fireRate;
        }
    }

    // initalizes reload process
    void Reload()
    {
        isReloading = true;
        reloadEndTime = Time.time + reloadTime;
        
        viewmodelAnimation.PlayReloadAnimation();
        reload1Sound.Play();
        reload3Sound.PlayDelayed(0.75f);
    }

    // animates bullet trail towards destination
    private IEnumerator SpawnTrail(TrailRenderer Trail, Vector3 hit)
    {
        float time = 0;
        Vector3 startPosition = Trail.transform.position;

        // instantiates the trails position over successive frames
        while (time < .1)
        {
            Trail.transform.position = Vector3.Lerp(startPosition, hit, time);
            time += Time.deltaTime / Trail.time;

            yield return null;
        }

        // trail reaches destination before being removed
        Trail.transform.position = hit;

        Destroy(Trail.gameObject, Trail.time);
    }

    void UpdateAmmoText()
    {
        ammoText.text = ammo + "/12";
    }

}