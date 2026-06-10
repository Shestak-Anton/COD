using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Damage;
using Game.Scripts.GameObjects.Components.Ground;
using Game.Scripts.GameObjects.Components.Health;
using Game.Scripts.GameObjects.Components.Move;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Snake
{
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(GroundedComponent), typeof(ImpulseComponent))]
    [RequireComponent(typeof(FollowerComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(CollisionAttackRequestComponent))]
    [RequireComponent(typeof(MeleeAttackComponent))]
    public sealed class Snake : MonoBehaviour
    {
        private MoveTransformComponent _moveTransformComponent;
        private MoveRequestComponent _moveRequestComponent;

        private HealthComponent _healthComponent;

        private MeleeAttackComponent _meleeAttackComponent;
        private AttackRequestComponent _attackRequestComponent;

        private void Awake()
        {
            _moveTransformComponent = GetComponent<MoveTransformComponent>();
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetAction(Move);
            _moveRequestComponent.SetCondition(MoveCondition);

            _meleeAttackComponent = GetComponent<MeleeAttackComponent>();
            _healthComponent = GetComponent<HealthComponent>();
            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(_meleeAttackComponent.Attack);
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;
    }
}