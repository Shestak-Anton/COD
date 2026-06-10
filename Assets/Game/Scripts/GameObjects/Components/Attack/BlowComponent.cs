using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Attack
{
    public sealed class BlowComponent : MonoBehaviour
    {
        public void Attack(ImpulseComponent target, Vector2 force)
        {
            if (target == null) return;
            var computeImpulse = ComputeImpulse(force);
            Debug.DrawRay(target.transform.position, computeImpulse, Color.green, 1f);
            target.ApplyImpulse(computeImpulse, transform.position);
        }

        private Vector2 ComputeImpulse(Vector2 force)
        {
            var signX = Mathf.Sign(transform.right.x);
            return new Vector2(signX * force.x, force.y);
        }
    }
}