/**
Controls first-person player movement using Unity's Input System
and CharacterController. Converts movement input into directions
relative to the player's orientation, applies gravity, and manages
the camera's head-bob animation. Restarts the current scene if
the player collides with an object tagged as Void.

Followed tutorial at this link: https://www.youtube.com/watch?v=JzZjPsVbibI&themeRefresh=1
**/
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    private PlayerInput playerInput;

    // controls speed and downward movement
    public float playerSpeed = 20f;
    private float myGravity = -10f;

    private CharacterController myCC;
    public Animator camAnim;
    
    // tracks moving for animation
    private bool isWalking;

    // stores input direction and calculated movements
    private Vector3 inputVector;
    private Vector3 movementVector;

    void Start()
    {
        myCC = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {
        GetInput();
        MovePlayer();
        CheckForHeadBob();

        camAnim.SetBool("isWalking", isWalking);
    }

    // reads player input and converts in to movement vector
    void GetInput()
    {
        // AI Generation used to update script from older tutorial
        Vector2 input = playerInput.actions["Move"].ReadValue<Vector2>();
        // End AI Generation

        // convert 2D input into horizontal 3D movement
        inputVector = new Vector3(input.x, 0f, input.y);
        inputVector.Normalize();
        inputVector = transform.TransformDirection(inputVector);

        // combine horizontal movement with a constant downward velocity
        movementVector = (inputVector * playerSpeed) + (Vector3.up * myGravity);
    }

    // move player with character controller
    void MovePlayer()
    {
        myCC.Move(movementVector * Time.deltaTime);
    }

    // check if player is walking fast enough to trigger animation
    void CheckForHeadBob()
    {
        if (myCC.velocity.magnitude > 0.1f)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
    }

    // restarts the current scene immediately if player collides with objet tagged as "void"
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Void"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

}
