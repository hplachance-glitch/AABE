/**
Manages the player's sliding and crouching mechanics using the
CharacterController. Applies an initial sliding force that gradually
decreases, reduces the player's height and movement speed, and checks
for overhead obstacles before allowing the player to stand again.
**/

using UnityEngine;
using UnityEngine.InputSystem;

//AI CODE Generated but reviewed and understood
public class PlayerSlide : MonoBehaviour 
{
    private CharacterController myCC;
    private PlayerInput playerInput;
    private PlayerMove playerMove;
    
    public AudioClip slideSound;
    private AudioSource audioSource;
    public ViewmodelAnimation viewmodelAnimation;

    [Header("Slide Physics")]
    // controls initial slide speed, duration, and rate of deceleration
    public float slideForce = 30f;
    public float slideDuration = 0.5f;
    public float slideDecay = 5f;

    // Editable minimum time before the slide can be canceled
    public float minSlideTime = 0.3f;

    [Header("Crouch Settings")]
    // defines player height when standing still and sliding
    public float normalHeight = 2f;
    public float slideHeight = 1f;

    // tracks current slide station, duration, direction, and speed
    public bool isSliding = false;
    private float slideTimer;
    private Vector3 slideDirection;
    private float currentSlideSpeed;
    
    // Variables to track and adjust speed
    private float originalSpeed;
    private bool speedHalved = false;

    // Variables to track slide duration and input release
    private float timeInSlide = 0f;
    private bool wantsToStandUp = false;

    void Start()
    {
        myCC = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        playerMove = GetComponent<PlayerMove>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleSlideInput();

        if (isSliding)
        {
            // Track total time spent in the current slide
            timeInSlide += Time.deltaTime;
            
            PerformSlide();

            // Only end the slide if the button is released AND the minimum time has passed
            if (wantsToStandUp && timeInSlide >= minSlideTime)
            {
                if (!Physics.Raycast(transform.position, Vector3.up, out RaycastHit hit, 2f))
                {
                    EndSlide();
                    audioSource.PlayOneShot(slideSound);
                }
            }
        }
        
    }

    void HandleSlideInput()
    {
        // starts slide if one is not already active and input was clicked
        if (playerInput.actions["Slide"].WasPressedThisFrame() && !isSliding)
        {
            StartSlide();
        }

        if (playerInput.actions["Slide"].WasReleasedThisFrame() && isSliding)
        {
            // Flag that the player let go, instead of instantly ending the slide
            wantsToStandUp = true;
        }
    }

    void StartSlide()
    {
        // reset state variables
        isSliding = true;
        wantsToStandUp = false; 
        timeInSlide = 0f;       

        // initalizes duration and speed
        slideTimer = slideDuration;
        currentSlideSpeed = slideForce;
        speedHalved = false;

        // stores original player movement speed
        originalSpeed = playerMove.playerSpeed;

        // retrieves horizontal movement input to determine slide direction 
        Vector2 input = playerInput.actions["Move"].ReadValue<Vector2>();
        Vector3 inputVector = new Vector3(input.x, 0f, input.y);

        // defaults to forward direction when idle
        if (inputVector.magnitude < 0.1f)
        {
            slideDirection = transform.forward;
        }

        else
        {
            // converts normalized input into world space direction
            inputVector.Normalize();
            slideDirection = transform.TransformDirection(inputVector);
        }

        myCC.height = slideHeight;
    }

    // applies slide with gradual deceleration
    void PerformSlide()
    {
        if (slideTimer > 0f && currentSlideSpeed >= 1f)
        {
            viewmodelAnimation.PlaySlideAnimation();

            // decreased remaining slide duration and speed
            slideTimer -= Time.deltaTime;
            currentSlideSpeed -= currentSlideSpeed * slideDecay * Time.deltaTime;

            // move player along established direction
            myCC.Move(slideDirection * currentSlideSpeed * Time.deltaTime);
        }

        else if (!speedHalved)
        {
            // reduce normal movement speed once momentum ends
            playerMove.playerSpeed = originalSpeed / 2f;
            speedHalved = true;
        }
    }

    // ends slide and restores normal movement settings
    void EndSlide()
    {
        isSliding = false;
        wantsToStandUp = false; // Ensure flag is cleared
        
        myCC.height = normalHeight;
        playerMove.playerSpeed = originalSpeed;
    }
}
// END AI GENERATION