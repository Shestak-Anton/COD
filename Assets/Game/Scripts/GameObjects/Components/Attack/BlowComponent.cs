using UnityEngine;

namespace Game.Attack
{
    public sealed class BlowComponent : MonoBehaviour
    {
        [SerializeField] private TriggerComponent _trigger;
        [SerializeField] private Vector2 _forces = Vector2.one;

        private ImpulseComponent _target;

        private void OnEnable() => _trigger.OnEntered += OnCollide;

        private void OnDisable() => _trigger.OnEntered -= OnCollide;


        private void OnCollide(Collider2D col) => _target = col.GetComponent<ImpulseComponent>();

        public void Attack() => _target?.ApplyImpulse(
            (_target.transform.position - transform.position).normalized * _forces
        );
    }
}