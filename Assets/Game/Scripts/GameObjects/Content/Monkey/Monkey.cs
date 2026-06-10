using Game.Attack;
using Game.Scripts.GameObjects.Content.Trap;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Monkey
{
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(CollisionAttackRequestComponent))]
    [RequireComponent(typeof(DamageDealerComponent), typeof(AttackRequestComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(JumpComponent), typeof(CollisionJumpRequestComponent))]
    [RequireComponent(typeof(ImpulseComponent), typeof(BlowComponent))]
    [RequireComponent(typeof(GroundedComponent), typeof(ExtraGravityComponent))]
    [RequireComponent(typeof(LookDistancedTargetComponent))]
    public sealed class Monkey : MonoBehaviour
    {
        [SerializeField] private Vector2 _punchForces = new(20f, 2f);

        private JumpRequestComponent _jumpRequestComponent;
        private JumpComponent _jumpComponent;

        private HealthComponent _healthComponent;
        private GroundedComponent _groundedComponent;

        private AttackRequestComponent _attackRequestComponent;
        private DamageDealerComponent _damageDealerComponent;
        private BlowComponent _blowComponent;

        private void Awake()
        {
            _jumpRequestComponent = GetComponent<JumpRequestComponent>();
            _jumpRequestComponent.SetCondition(JumpCondition);
            _jumpRequestComponent.SetAction(Jump);

            _jumpComponent = GetComponent<JumpComponent>();
            _healthComponent = GetComponent<HealthComponent>();
            _groundedComponent = GetComponent<GroundedComponent>();

            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(DealDamage);
            _attackRequestComponent.SetCondition(ActiveConditions);
            _damageDealerComponent = GetComponent<DamageDealerComponent>();
            _blowComponent = GetComponent<BlowComponent>();
        }

        private bool JumpCondition() => _healthComponent.IsAlive && _groundedComponent.IsGrounded;

        private void Jump(Vector3 direction) => _jumpComponent.Jump(direction);

        private bool ActiveConditions() => _healthComponent.IsAlive;

        private void DealDamage(GameObject target)
        {
            // if (target.TryGetComponent<HealthComponent>(out var healthComponent))
            // {
            //     _damageDealerComponent.Deal(healthComponent);
            // }

            if (target.TryGetComponent<ImpulseComponent>(out var impulseComponent))
            {
                _blowComponent.Attack(impulseComponent, _punchForces);
            }
        }
    }
}