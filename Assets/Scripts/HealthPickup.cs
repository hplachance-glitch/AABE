/**
Manages health pickups that restore a specified amount of player
health upon contact. Uses a continuous floating animation to make
the pickup visually identifiable and removes it once collected.
**/
using UnityEngine;

public class HealthPickup : MonoBehaviour, IInteractable
{
    // heal amount
    public int healAmount;

    // float animation numbers
    public float floatSpeed = 2f;
    public float floatHeight = 0.2f;

    public Vector3 startPosition;
    private PlayerHealth playerHealth;

    void Start()
    {
        // stores start position
        startPosition = transform.position;
    }

    void Update()
    {
        // AI GENERATED
        // smooth floating and rotation
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        // END AI GENERATION
    }

    // detects when player collides with object
    void OnTriggerEnter(Collider other)
    {
        // initiates collection if player has health componet
        playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            Interact();
        }
    }

    // restores player health and removes object
    public void Interact()
    {
        playerHealth.Heal(healAmount);
        Destroy(gameObject);
    }
    
}
