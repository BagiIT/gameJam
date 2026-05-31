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

    [Header("Attack")]
    public int damage = 100000;
    public float attackCooldown = 1f;
    public float attackRange = 1f;
    public float attackRadius = 0.6f;
    public LayerMask enemyLayer;

    [Header("Animation")]
    public Animator animator;

    [Header("Sprite")]
    public SpriteRenderer spriteRenderer;

    private Vector2 lastMoveDirection = Vector2.down;
    private float nextAttackTime = 0f;
    private bool inputEnabled = true;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (MainBase.Instance != null && MainBase.Instance.CurrentState == State.StartMenu)
        {
            inputEnabled = false;
        }
    }

    void Update()
    {
        if (!inputEnabled)
            return;

        if (MainBase.Instance != null && MainBase.Instance.CurrentState == State.GameOver)
            return;

        HandleMove();
        HandleZoom();
        HandleAttack();
    }

    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;

        if (!inputEnabled && animator != null)
        {
            animator.SetBool("IsRunning", false);
        }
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

        bool isRunning = move != Vector2.zero;

        if (isRunning)
        {
            lastMoveDirection = move;
        }

        if (spriteRenderer != null)
        {
            if (move.x < 0)
                spriteRenderer.flipX = true;
            else if (move.x > 0)
                spriteRenderer.flipX = false;
        }

        if (animator != null)
        {
            animator.SetBool("IsRunning", isRunning);
        }

        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    void HandleZoom()
    {
        if (playerCamera == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        playerCamera.orthographicSize -= scroll * zoomSpeed;
        playerCamera.orthographicSize = Mathf.Clamp(
            playerCamera.orthographicSize,
            minZoom,
            maxZoom
        );
    }

    void HandleAttack()
    {
        bool attackPressed =
            Mouse.current.leftButton.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame;

        if (!attackPressed) return;
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        SlashAttack();
    }

    void SlashAttack()
    {
        Vector2 attackCenter = (Vector2)transform.position + lastMoveDirection * attackRange;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackCenter,
            attackRadius,
            enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
        }

        Debug.Log("Slash attack!");
    }
}