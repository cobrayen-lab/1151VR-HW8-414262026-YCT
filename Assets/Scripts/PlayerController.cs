using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6.8f;
    [SerializeField] private float jumpSpeed = 13.6f;
    [SerializeField] private Collider2D finishFlag;
    [SerializeField] private LayerMask platformLayers = ~0;

    private static readonly int Walking = Animator.StringToHash("Walking");
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
    private Rigidbody2D body;
    private CircleCollider2D playerCollider;
    private Animator animator;
    private ContactFilter2D groundFilter;
    private Vector2 startPosition;
    private float movement;
    private float jumpBuffer;
    private float coyoteTime;
    private bool loadingClearScene;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<CircleCollider2D>();
        animator = GetComponent<Animator>();
        startPosition = body.position;
        groundFilter.SetLayerMask(platformLayers);
        groundFilter.useTriggers = false;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        movement = (keyboard.rightArrowKey.isPressed ? 1f : 0f)
                 - (keyboard.leftArrowKey.isPressed ? 1f : 0f);
        if (movement != 0f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(movement);
            transform.localScale = scale;
        }

        if (keyboard.spaceKey.wasPressedThisFrame)
            jumpBuffer = 0.12f;
    }

    private void FixedUpdate()
    {
        if (body.position.y < startPosition.y - 4f || Mathf.Abs(body.position.x) > 8f)
        {
            body.position = startPosition;
            body.linearVelocity = Vector2.zero;
            jumpBuffer = 0f;
            coyoteTime = 0f;
            animator.SetBool(Walking, false);
            return;
        }

        bool grounded = IsGrounded();
        coyoteTime = grounded ? 0.08f : Mathf.Max(0f, coyoteTime - Time.fixedDeltaTime);
        body.linearVelocityX = movement * moveSpeed;

        if (jumpBuffer > 0f && coyoteTime > 0f)
        {
            body.linearVelocityY = 0f;
            body.AddForce(Vector2.up * (jumpSpeed * body.mass), ForceMode2D.Impulse);
            jumpBuffer = 0f;
            coyoteTime = 0f;
            grounded = false;
        }

        jumpBuffer = Mathf.Max(0f, jumpBuffer - Time.fixedDeltaTime);
        animator.SetBool(Walking, grounded && movement != 0f);
    }

    private bool IsGrounded()
    {
        if (body.linearVelocityY > 0.1f)
            return false;

        int count = playerCollider.GetContacts(groundFilter, contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y >= 0.55f)
                return true;
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other != finishFlag || loadingClearScene)
            return;

        loadingClearScene = true;
        SceneManager.LoadScene("ClearScene");
    }
}
