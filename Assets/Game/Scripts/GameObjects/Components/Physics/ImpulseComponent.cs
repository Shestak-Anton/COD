using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Physics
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
        
        public void ApplyImpulse(Vector3 force, Vector3 fromPosition)
        {
            var velocity = _rigidbody.linearVelocity;
            velocity.y = 0f;
            _rigidbody.linearVelocity = velocity;
            force.x = fromPosition.x > _rigidbody.position.x
                ? -Mathf.Abs(force.x)
                :  Mathf.Abs(force.x);
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
        }
        
    }
}