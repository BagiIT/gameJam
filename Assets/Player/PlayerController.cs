using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Camera Zoom")]
    public Camera playerCamera;
    public float zoomSpeed = 5f;
    public float minZoom = 20f;
    public float maxZoom = 80f;

    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMove();
        HandleZoom();
    }

    void HandleMove()
    {
        Vector2 move = Vector2.zero;
        if (Keyboard.current.wKey.isPressed)
            move.y += 1;
        if (Keyboard.current.sKey.isPressed)
            move.y -= 1;
        if (Keyboard.current.aKey.isPressed)
            move.x -= 1;
        if (Keyboard.current.dKey.isPressed)
            move.x += 1;

        move = move.normalized;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    void HandleZoom()
    {
        if (playerCamera == null) return;
        float scroll = Mouse.current.scroll.ReadValue().y;
        playerCamera.orthographicSize -= scroll * zoomSpeed;
        playerCamera.orthographicSize = Mathf.Clamp(
            playerCamera.orthographicSize,
            minZoom,
            maxZoom
        );
    }
}
