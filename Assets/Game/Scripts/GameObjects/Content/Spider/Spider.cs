using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Damage;
using Game.Scripts.GameObjects.Components.Gravity;
using Game.Scripts.GameObjects.Components.Ground;
using Game.Scripts.GameObjects.Components.Health;
using Game.Scripts.GameObjects.Components.Move;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Spider
{
    [RequireComponent(typeof(GroundedComponent), typeof(ImpulseComponent), typeof(ExtraGravityComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(CollisionAttackRequestComponent),
        typeof(MeleeAttackComponent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent), typeof(PatrolComponent))]
    public sealed class Spider : MonoBehaviour
    {
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private AttackRequestComponent _attackRequestComponent;
        private HealthComponent _healthComponent;
        private GroundedComponent _groundedComponent;
        private MeleeAttackComponent _meleeAttackComponent;

        private void Awake()
        {
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetCondition(ActiveConditions);
            _moveRequestComponent.SetAction(Move);

            _moveTransformComponent = GetComponent<MoveTransformComponent>();

            _meleeAttackComponent = GetComponent<MeleeAttackComponent>();
            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(_meleeAttackComponent.Attack);
            _attackRequestComponent.SetCondition(ActiveConditions);

            _healthComponent = GetComponent<HealthComponent>();
            _groundedComponent = GetComponent<GroundedComponent>();
        }

        private bool ActiveConditions() => _healthComponent.IsAlive && _groundedComponent.IsGrounded;
        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);
    }
}