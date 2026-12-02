/**
Detects when the player enters a designated trigger zone and
invokes a configurable UnityEvent.
**/
using UnityEngine;
using UnityEngine.Events;

public class TriggerZone : MonoBehaviour
{
    // stores configurable actions to execute when player enters zone
    public UnityEvent onPlayerEnter;

    private void OnTriggerEnter(Collider other)
    {
        // only player tag can activate trigger zone
        if (other.CompareTag("Player"))
        {
            // invoke event
            onPlayerEnter.Invoke();
        }
    }
}