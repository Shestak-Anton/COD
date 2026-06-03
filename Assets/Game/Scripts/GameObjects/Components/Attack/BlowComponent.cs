using UnityEngine;

namespace Game.Attack
{
    public sealed class BlowComponent : MonoBehaviour
    {
        [SerializeField] private TriggerComponent _trigger;
        private ImpulseComponent _target;

        private void OnEnable()
        {
            _trigger.OnEntered += OnCollide;
            _trigger.OnExited += OnExit;
        }

        private void OnDisable()
        {
            _trigger.OnEntered -= OnCollide;
            _trigger.OnExited -= OnExit;
        }

        private void OnExit(Collider2D col) => _target = null;

        private void OnCollide(Collider2D col) => _target = col.GetComponent<ImpulseComponent>();

        public void Attack(Vector2 force)
        {
            if (_target == null) return;
            Debug.Log(force);
            var computeImpulse = ComputeImpulse(force);
            Debug.DrawRay(_target.transform.position, computeImpulse, Color.green, 1f); 
            _target.ApplyImpulse(computeImpulse);
        }

        private Vector2 ComputeImpulse(Vector2 force)
        {
            var signX = Mathf.Sign(transform.right.x);
            return new Vector2(signX * force.x, force.y);
        }
    }
}