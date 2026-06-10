using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Damage;
using Game.Scripts.GameObjects.Components.Gravity;
using Game.Scripts.GameObjects.Components.Ground;
using Game.Scripts.GameObjects.Components.Health;
using Game.Scripts.GameObjects.Components.Look;
using Game.Scripts.GameObjects.Components.Move;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Monkey
{
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(CollisionAttackRequestComponent))]
    [RequireComponent(typeof(MeleeAttackComponent), typeof(AttackRequestComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(JumpComponent), typeof(CollisionJumpRequestComponent))]
    [RequireComponent(typeof(ImpulseComponent))]
    [RequireComponent(typeof(GroundedComponent), typeof(ExtraGravityComponent))]
    [RequireComponent(typeof(LookDistancedTargetComponent))]
    public sealed class Monkey : MonoBehaviour
    {
        private JumpRequestComponent _jumpRequestComponent;
        private JumpComponent _jumpComponent;

        private HealthComponent _healthComponent;
        private GroundedComponent _groundedComponent;

        private AttackRequestComponent _attackRequestComponent;
        private MeleeAttackComponent _meleeAttackComponent;

        private void Awake()
        {
            _jumpRequestComponent = GetComponent<JumpRequestComponent>();
            _jumpRequestComponent.SetCondition(JumpCondition);
            _jumpRequestComponent.SetAction(Jump);

            _jumpComponent = GetComponent<JumpComponent>();
            _healthComponent = GetComponent<HealthComponent>();
            _groundedComponent = GetComponent<GroundedComponent>();

            _meleeAttackComponent = GetComponent<MeleeAttackComponent>();
            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(_meleeAttackComponent.Attack);
            _attackRequestComponent.SetCondition(ActiveConditions);
        }

        private bool JumpCondition() => _healthComponent.IsAlive && _groundedComponent.IsGrounded;

        private void Jump(Vector3 direction) => _jumpComponent.Jump(direction);

        private bool ActiveConditions() => _healthComponent.IsAlive;

        
    }
}