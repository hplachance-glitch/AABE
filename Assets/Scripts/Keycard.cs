using NUnit.Framework;
using System.Collections;
using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;

public class Keycard : MonoBehaviour, IInteractable
{
    public static bool hasKeycard = false;

    public GameObject keycardIcon;
    private static GameObject activeIcon;

    public AudioClip sound;
    private AudioSource audioSource;

    public float floatSpeed = 2f;
    public float floatHeight = 0.2f;
    public float rotationSpeed = 50f;

    private Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        Interact();
    }

    public void Interact()
    {
        hasKeycard = true;
        activeIcon = keycardIcon;
        activeIcon.SetActive(true);
        audioSource.PlayOneShot(sound);

        StartCoroutine(Destroy());
    }

    public static void RemoveKeycard()
    {
        hasKeycard = false;

        if (activeIcon != null)
        {
            activeIcon.SetActive(false);
        }

        activeIcon = null;
    }
        private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(1f);

        Destroy(gameObject);
    }
}
