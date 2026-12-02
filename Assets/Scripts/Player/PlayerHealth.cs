/**
Manages the player's health, including damage, healing, and death.
Updates the health bar to reflect changes in health and triggers
the corresponding visual and audio effects. Restarts the current
scene when the player's health is depleted.
**/
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    // canvas slider
    [SerializeField] private Slider healthBar;

    // sets max health setting and current health vars
    public int maxHealth;
    private int health;

    // heal sound setup
    public AudioClip healSound;
    private AudioSource audioSource;

    private PlayerDamageEffect damageEffects;
    private PlayerHealEffect healEffects;
    

    void Start()
    {
        // sets current health to max health
        health = maxHealth;

        // sets initial values for slider
        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        // display in integer increments
        healthBar.wholeNumbers = true;

        UpdateHealthBar();

        damageEffects = GetComponent<PlayerDamageEffect>();
        healEffects = GetComponent<PlayerHealEffect>();
        audioSource = GetComponent<AudioSource>();
    }

    // implements IDamageable
    public void TakeDamage(int damage)
    {
        // reduces health by damage amount, update visual, and play effects
        health -= damage;

        UpdateHealthBar();

        damageEffects.PlayDamageEffects();

        // reload scene if player dies
        if (health <= 0)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
    }

    // restores player health when colliding with health pickups
    public void Heal(int healAmount)
    {
        // play audio and effects
        audioSource.PlayOneShot(healSound);
        healEffects.PlayHealEffects();

        // makes sure player health isn't updated past max health
        if ((health + healAmount) >= maxHealth)
        {
            health = maxHealth;
            UpdateHealthBar();
        }
        else
        {
            health += healAmount;
            UpdateHealthBar();
        }
    }

    // update slider visual
    void UpdateHealthBar()
    {
        healthBar.value = health;
    }
}
