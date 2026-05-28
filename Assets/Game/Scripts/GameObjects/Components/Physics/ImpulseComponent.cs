using UnityEngine;

namespace Game
{
    public sealed class ImpulseComponent : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;

        public void ApplyImpulse(Vector3 force)
        {
            var velocity = _rigidbody.linearVelocity;
            velocity.y = 0f;
            _rigidbody.linearVelocity = velocity;
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
        }
    }
}