using UnityEngine;

namespace PilgrimsProgress.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveAcceleration = 35f;
        [SerializeField] private float maxMoveSpeed = 6f;
        [SerializeField] private float groundLinearDrag = 10f;
        [SerializeField] private float airLinearDrag = 2f;
        [SerializeField] private float jumpForce = 12f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBuffer = 0.15f;
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;

        [Header("Audio")]
        [SerializeField] private AudioSource footstepSource;
        [SerializeField] private AudioSource landingSource;

        private Rigidbody2D body;
        private PlayerAnimationController animationController;
        private float coyoteCounter;
        private float jumpBufferCounter;
        private float moveInput;
        private bool facingRight = true;
        private bool isGrounded;

        public float NormalizedSpeed => Mathf.Abs(body.velocity.x) / maxMoveSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            animationController = GetComponent<PlayerAnimationController>();
        }

        private void Update()
        {
            moveInput = Input.GetAxisRaw("Horizontal");
            HandleFlip(moveInput);
            CountTimers();
            ReadJump();
            UpdateFootstepAudio();
        }

        private void FixedUpdate()
        {
            ApplyMovement();
            ApplyDrag();
            CheckGrounded();
        }

        private void ApplyMovement()
        {
            body.AddForce(Vector2.right * moveInput * moveAcceleration);
            var clampedX = Mathf.Clamp(body.velocity.x, -maxMoveSpeed, maxMoveSpeed);
            body.velocity = new Vector2(clampedX, body.velocity.y);
        }

        private void ReadJump()
        {
            if (Input.GetButtonDown("Jump"))
            {
                jumpBufferCounter = jumpBuffer;
            }

            if (jumpBufferCounter > 0 && (isGrounded || coyoteCounter > 0))
            {
                PerformJump();
            }
        }

        private void PerformJump()
        {
            body.velocity = new Vector2(body.velocity.x, 0f);
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpBufferCounter = 0;
            coyoteCounter = 0;
        }

        private void HandleFlip(float direction)
        {
            if (direction > 0 && !facingRight)
            {
                Flip();
            }
            else if (direction < 0 && facingRight)
            {
                Flip();
            }
        }

        private void Flip()
        {
            facingRight = !facingRight;
            var localScale = transform.localScale;
            localScale.x *= -1;
            transform.localScale = localScale;
        }

        private void CheckGrounded()
        {
            bool wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);
            if (isGrounded)
            {
                coyoteCounter = coyoteTime;
            }

            if (animationController && wasGrounded != isGrounded)
            {
                animationController.SetGrounded(isGrounded);
            }
        }

        private void CountTimers()
        {
            if (coyoteCounter > 0)
            {
                coyoteCounter -= Time.deltaTime;
            }

            if (jumpBufferCounter > 0)
            {
                jumpBufferCounter -= Time.deltaTime;
            }
        }

        private void ApplyDrag()
        {
            float drag = isGrounded ? groundLinearDrag : airLinearDrag;
            body.drag = drag;
        }

        private void UpdateFootstepAudio()
        {
            if (!footstepSource) return;

            bool shouldPlay = isGrounded && Mathf.Abs(body.velocity.x) > 0.1f;
            if (shouldPlay && !footstepSource.isPlaying)
            {
                footstepSource.Play();
            }
            else if (!shouldPlay && footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }

        public void OnLanded()
        {
            landingSource?.Play();
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!groundCheck) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
#endif
    }
}
