using System.Collections;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform player;
    [SerializeField] private TMP_Text lockedDoorText;

    public float displayTime = 1.5f;
    public float fadeTime = 0.2f;

    public float openSpeed = 2f;
    public float openHeight = 3f;
    public float openDuration = 3f;
    public float openDistance = 3f;

    public bool isLocked = false;

    public bool isTrap = false;
    private bool isOpen = false;

    private bool hasShownMessage = false;

    [SerializeField] private AudioClip Sound;
    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip unlockSound;
    private AudioSource audioSource;

    Vector3 closedPosition;
    Vector3 openPosition;

    public void Awake()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
        audioSource = GetComponent<AudioSource>();

        if (isTrap == true)
        {
            isLocked = true;
        }
    }

    public void Update()
    {
        if (Vector3.Distance (player.position, transform.position) <= openDistance)
        {
            Interact();
        }
        else
        {
            hasShownMessage = false;
        }
    }

    public void Interact()
    {
        if (!isOpen)
        {
            if (isLocked)
            {
                if (!Keycard.hasKeycard)
                {
                    if (!hasShownMessage && !lockedDoorText.gameObject.activeSelf)
                    {
                        hasShownMessage = true;
                        audioSource.PlayOneShot(lockedSound);

                        StartCoroutine(ShowLockedMessage());
                    }
                    
                    return;
                }
                
                audioSource.PlayOneShot(unlockSound);

                isLocked = false;
                Keycard.RemoveKeycard();
            }

            StartCoroutine(OpenAndCloseDoor());
        }
    }

    private IEnumerator OpenAndCloseDoor()
    {
        audioSource.PlayOneShot(Sound);
        isOpen = true;
        yield return MoveDoor(openPosition);

        yield return new WaitForSeconds(openDuration);

        yield return MoveDoor(closedPosition);

        isOpen = false;
    }

    private IEnumerator MoveDoor(Vector3 position)
    {
        while (Vector3.Distance(transform.position, position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, position, openSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = position;
    }

    public void TriggerTrap()
    {
            isLocked = false; 
            StartCoroutine(OpenAndCloseDoor());
    }

    // AI Generated
    private IEnumerator ShowLockedMessage()
    {
        lockedDoorText.alpha = 0;
        lockedDoorText.gameObject.SetActive(true);

        // Fade in
        while (lockedDoorText.alpha < 1)
        {
            lockedDoorText.alpha = Mathf.MoveTowards(
                lockedDoorText.alpha, 1, Time.deltaTime / fadeTime);

            yield return null;
        }

        // Display message
        yield return new WaitForSeconds(displayTime);

        // Fade out
        while (lockedDoorText.alpha > 0)
        {
            lockedDoorText.alpha = Mathf.MoveTowards(
                lockedDoorText.alpha, 0, Time.deltaTime / fadeTime);

            yield return null;
        }

        lockedDoorText.gameObject.SetActive(false);
    }
}
