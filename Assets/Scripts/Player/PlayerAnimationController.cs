using UnityEngine;

namespace PilgrimsProgress.Player
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAnimationController : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int GroundedHash = Animator.StringToHash("Grounded");

        private Animator animator;
        private PlayerController controller;
        private bool grounded;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            controller = GetComponent<PlayerController>();
        }

        private void Update()
        {
            animator.SetFloat(SpeedHash, controller.NormalizedSpeed);
            animator.SetBool(GroundedHash, grounded);
        }

        public void SetGrounded(bool value)
        {
            grounded = value;
            if (value)
            {
                controller.OnLanded();
            }
        }
    }
}
