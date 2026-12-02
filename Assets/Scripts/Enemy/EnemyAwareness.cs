/**
Detects the player within a specified radius when there is
a clear line of sight. Maintains awareness after detection,
even if the player moves behind an obstacle.
**/
using UnityEngine;

public class EnemyAwareness : MonoBehaviour
{
    // sets variable
    public bool IsAggro;
    public float awarenessRadius;

    private Transform playersTransform;


    // find player and store their position for tracking
    void Start()
    {
        playersTransform = FindAnyObjectByType<PlayerMove>().transform;
    }

    // skip rest of checks if enemy is already aware of player
    void Update()
    {
        if (IsAggro)
        {
            return;
        }

        // calculate distance between enemy and player
        float dis = Vector3.Distance(transform.position, playersTransform.position);

        // AI GENERATED
        // checks if player is within awarness radius
        if (dis < awarenessRadius)
        {
            // offset the position vertically to account for player height 
            Vector3 sightPosition = transform.position + Vector3.up * 1.5f;
            Vector3 playerPosition = playersTransform.position + Vector3.up * 1f;

            // calculate the direction and distance of detection raycast
            Vector3 direction = playerPosition - sightPosition;

            // Check what the enemy sees first
            if (Physics.Raycast(sightPosition, direction.normalized,
                out RaycastHit hit, direction.magnitude,
                ~0, QueryTriggerInteraction.Ignore))
            {
                // Only detect the player if the first object hit is the player
                if (hit.collider.GetComponentInParent<PlayerMove>() != null)
                {
                    IsAggro = true;
                }
            }
        }
        // END AI GENERATION
    }
}
