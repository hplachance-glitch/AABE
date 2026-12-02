/**
Keeps the enemy's sprite facing the player to create a billboard
effect within the 3D environment. Supports both unrestricted rotation
and horizontal-only rotation to maintain an upright sprite.
**/
using UnityEngine;

public class EnemySpriteLook : MonoBehaviour
{
    private Transform target;
    public bool canLookVertically;

    // locate the player and store their Transform as the rotation target.
    void Start()
    {
        target = FindAnyObjectByType<PlayerMove>().transform; //change to PlayerMove later
    }

    void Update()
    {
        // rotate the sprite towards the player if it can look vertically
        if (canLookVertically)
        {
            transform.LookAt(target);
        }
        // match the target's height to sprite's current height to prevent vertical tilting.
        else
        {
            Vector3 modifiedTarget = target.position;
            modifiedTarget.y = transform.position.y;

            transform.LookAt(modifiedTarget);
        }
    }
}
