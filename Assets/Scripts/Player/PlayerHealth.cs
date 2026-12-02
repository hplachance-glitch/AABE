using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private Slider healthBar;

    public int maxHealth;
    private int health;
    public AudioClip healSound;
    private AudioSource audioSource;

    private PlayerDamageEffect damageEffects;
    private PlayerHealEffect healEffects;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;

        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        healthBar.wholeNumbers = true;

        UpdateHealthBar();

        damageEffects = GetComponent<PlayerDamageEffect>();
        healEffects = GetComponent<PlayerHealEffect>();
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        UpdateHealthBar();

        damageEffects.PlayDamageEffects();

        if (health <= 0)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
    }

    public void Heal(int healAmount)
    {
        audioSource.PlayOneShot(healSound);
        healEffects.PlayHealEffects();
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

    void UpdateHealthBar()
    {
        healthBar.value = health;
    }
}
