using UnityEngine;

namespace Game
{
    public sealed class JumpComponent : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private float _force;

        public void Jump(Vector3 direction)
        {
            var velocity = _rigidbody.linearVelocity;
            velocity.y = 0f;
            _rigidbody.linearVelocity = velocity;
            _rigidbody.AddForce(direction * _force, ForceMode2D.Impulse);
        }
    }
}