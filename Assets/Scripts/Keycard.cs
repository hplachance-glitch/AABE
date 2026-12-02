/**
Manages keycard collection and possession for unlocking doors.
Provides a floating and rotating animation to identify the pickup,
plays audio feedback upon collection, and updates the player's
UI to indicate whether a keycard is currently held.
**/
using System.Collections;
using UnityEngine;

public class Keycard : MonoBehaviour, IInteractable
{
    public static bool hasKeycard = false;

    // canvas icon
    public GameObject keycardIcon;
    private static GameObject activeIcon;

    public AudioClip sound;
    private AudioSource audioSource;

    // float numbers for object
    public float floatSpeed = 2f;
    public float floatHeight = 0.2f;
    public float rotationSpeed = 50f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
        hasKeycard = false;
    }

    void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
    }

    // interacts once player collides
    void OnTriggerEnter(Collider other)
    {
        Interact();
    }

    public void Interact()
    {
        // sets bool to true and sets icon to active
        hasKeycard = true;
        activeIcon = keycardIcon;
        activeIcon.SetActive(true);
        audioSource.PlayOneShot(sound);

        StartCoroutine(Destroy());
    }

    // removes keycard from view by deactivating canvas icon
    public static void RemoveKeycard()
    {
        hasKeycard = false;

        if (activeIcon != null)
        {
            activeIcon.SetActive(false);
        }

        activeIcon = null;
    }

    // coroutine to destroy object so doesn't interfere with pickup sound
    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(1f);

        Destroy(gameObject);
    }
}
