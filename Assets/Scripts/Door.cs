/**
Manages automatic door interactions based on player proximity,
including opening, closing, keycard access, and trap activation.
Provides audio feedback for successful and denied access and
displays a temporary fading message when a locked door is accessed
without a keycard.
**/
using System.Collections;
using TMPro;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform player;
    [SerializeField] private TMP_Text lockedDoorText;

    // control display duration and fading speed of locked door
    public float displayTime = 1.5f;
    public float fadeTime = 0.2f;

    // defines door attribute numbers
    public float openSpeed = 2f;
    public float openHeight = 3f;
    public float openDuration = 3f;
    public float openDistance = 3f;

    // determines if is a locked door
    public bool isLocked = false;

    // determines if set with trap mechanism
    public bool isTrap = false;

    private bool isOpen = false;

    // helps handle locked door message
    private bool hasShownMessage = false;

    // audios associated with door
    [SerializeField] private AudioClip Sound;
    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip unlockSound;
    private AudioSource audioSource;

    Vector3 closedPosition;
    Vector3 openPosition;

    // set closed and open position
    public void Awake()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
        audioSource = GetComponent<AudioSource>();

        // trap doors are initiated as locked
        if (isTrap == true)
        {
            isLocked = true;
        }
    }

    // automaticaally initation when player is in door radius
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

    // handles door interacting set based what it is marked as
    public void Interact()
    {
        if (!isOpen)
        {
            // starts condition checking if locked
            if (isLocked)
            {
                if (!Keycard.hasKeycard)
                {
                    // if the player does not have keycard and text not already active
                    if (!hasShownMessage && !lockedDoorText.gameObject.activeSelf)
                    {
                        // play locked sound and start the coroutine for displaying message
                        hasShownMessage = true;
                        audioSource.PlayOneShot(lockedSound);

                        StartCoroutine(ShowLockedMessage());
                    }
                    // exit befor unlocking or opening door
                    return;
                }
                
                // plays unlock sound, unlocks door, and removes the keycard from view
                audioSource.PlayOneShot(unlockSound);

                isLocked = false;
                Keycard.RemoveKeycard();
            }

            // starts open door coroutine
            StartCoroutine(OpenAndCloseDoor());
        }
    }

    private IEnumerator OpenAndCloseDoor()
    {
        // play door opening sound and change position
        audioSource.PlayOneShot(Sound);
        isOpen = true;

        yield return MoveDoor(openPosition);

        // keep open for set time and close
        yield return new WaitForSeconds(openDuration);

        yield return MoveDoor(closedPosition);

        isOpen = false;
    }

    // gradually moves door during specified position
    private IEnumerator MoveDoor(Vector3 position)
    {
        while (Vector3.Distance(transform.position, position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, position, openSpeed * Time.deltaTime);

            yield return null;
        }

        // ensure the door reaches its exact position
        transform.position = position;
    }

    // allows external trap mechanism to trigger
    public void TriggerTrap()
    {
            isLocked = false; 
            StartCoroutine(OpenAndCloseDoor());
    }

    // AI Generated with understanding
    private IEnumerator ShowLockedMessage()
    {
        // activate text while keeping transparent
        lockedDoorText.alpha = 0;
        lockedDoorText.gameObject.SetActive(true);

        // gradually increase opacity until message visible
        while (lockedDoorText.alpha < 1)
        {
            lockedDoorText.alpha = Mathf.MoveTowards(
                lockedDoorText.alpha, 1, Time.deltaTime / fadeTime);

            yield return null;
        }

        // display message for set time
        yield return new WaitForSeconds(displayTime);

        // decrease opacity until transparent
        while (lockedDoorText.alpha > 0)
        {
            lockedDoorText.alpha = Mathf.MoveTowards(
                lockedDoorText.alpha, 0, Time.deltaTime / fadeTime);

            yield return null;
        }
        // END AI GENERATION

        // set object to inactive
        lockedDoorText.gameObject.SetActive(false);
    }
}
