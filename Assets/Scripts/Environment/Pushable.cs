using UnityEngine;

namespace PilgrimsProgress.Environment
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Pushable : MonoBehaviour
    {
        [SerializeField] private float maxHorizontalVelocity = 4f;
        [SerializeField] private float groundFriction = 2f;

        private Rigidbody2D body;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            var velocity = body.velocity;
            velocity.x = Mathf.Clamp(velocity.x, -maxHorizontalVelocity, maxHorizontalVelocity);
            velocity.x = Mathf.MoveTowards(velocity.x, 0f, groundFriction * Time.fixedDeltaTime);
            body.velocity = velocity;
        }
    }
}
