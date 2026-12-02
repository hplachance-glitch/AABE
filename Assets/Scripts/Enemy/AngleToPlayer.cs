/**
Determines the enemy's viewing angle relative to the player and
converts it into one of eight directional sprite indices.
Flips the sprite horizontally based on the player's relative
position to maintain consistent directional visuals.
**/
using UnityEngine;
using UnityEngine.UIElements;

public class AlignToPlayer : MonoBehaviour
{
    // sets player, player position, and direction
    private Transform player;
    private Vector3 targetPos;
    private Vector3 targetDir;

    private SpriteRenderer spriteRenderer;
    // stores the signed angle between the player and the enemy's forward direction
    private float angle;
    // stores the most recently calculated directional sprite index
    public int lastIndex;
    
    // located player and find enemy's sprite renderer
    void Start()
    {
        player = FindAnyObjectByType<PlayerMove>().transform; //change to PlayerMove later
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        // Get Target pos and dir based on the parent's position
        targetPos = new Vector3(player.position.x, transform.parent.position.y, player.position.z);
        targetDir = targetPos - transform.parent.position;

        // Get angle using the ENEMY BODY's forward direction, not the sprite's
        angle = Vector3.SignedAngle(targetDir, transform.parent.forward, Vector3.up);

        // Flip sprite
        Vector3 tempScale = Vector3.one;

        if (angle > 0)
        {
            tempScale.x *= -1f;
        }

        spriteRenderer.transform.localScale = tempScale;
        
        // update the directional index based on calculated angle
        lastIndex = GetIndex(angle);
    }

    // maps the signed viewing angle to one of the eight directional sprite indices
    private int GetIndex(float angle)
    {
        // front facing and positive-angle directions
        if(angle > -22.5f && angle < 22.5f)
            return 0;
        if(angle >= 22.5f && angle < 67.5f)
            return 7;
        if(angle >= 67.5f && angle < 112.5f)
            return 6;
        if(angle >= 112.5f && angle < 157.5f)
            return 5;

        // back facing direction acounting for 180/-180 degree boundary.
        if(angle <= -157.5f || angle >= 157.5f) 
            return 4;
        if(angle >= -157.5f && angle < -112.5f)
            return 3;
        if(angle >= -112.5f && angle < -67.5f)
            return 2;
        if(angle >= -67.5f && angle <= -22.5f)
            return 1;

        return lastIndex;
    }

    // displays directional debugging guides in the scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, targetPos);
    }
}