/**
Controls the player's horizontal rotation using mouse input.
Applies adjustable sensitivity and smoothing to reduce abrupt
movements and disables rotation while the game is paused.
**/
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    private PlayerInput playerInput;

    // controls smoothing amount for mouse movement
    public float smoothing = 1.5f;

    // stores raw and smoothed mouse input
    private float xMousePos;
    private float smoothedMousePos;

    // stores player's accumulated horizontal rotation
    private float currentLookingPos;

    void Start()
    {
        // retrieve component for player input
        playerInput = GetComponent<PlayerInput>();

        // lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // disable when paused
        if (PauseMenu.IsPaused) return;

        GetInput();
        ModifyInput();
        MovePlayer();
    }

    // read player horizontal movement from input action
    void GetInput()
    {
        Vector2 input = playerInput.actions["Look"].ReadValue<Vector2>();

        xMousePos = input.x;
    }

    // adjust input according to sensitivity settings
    void ModifyInput()
    {
        xMousePos *= PauseMenu.MouseSensitivity * smoothing;
        smoothedMousePos = Mathf.Lerp(smoothedMousePos, xMousePos, 1f / smoothing);
    }

    // accumulates horizontal movement and applies rotation around player's vertical axis
    void MovePlayer()
    {
        currentLookingPos += smoothedMousePos;
        transform.localRotation = Quaternion.AngleAxis(currentLookingPos, transform.up);
    }
}