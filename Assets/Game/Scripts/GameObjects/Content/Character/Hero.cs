using Game.Attack;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Character
{
    [RequireComponent(typeof(GroundedComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(ImpulseComponent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(AttackComponent))]
    public sealed class Hero : MonoBehaviour
    {
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private JumpRequestComponent _jumpRequestComponent;
        private ImpulseComponent _impulseComponent;

        private GroundedComponent _groundedComponent;

        private HealthComponent _healthComponent;

        private AttackRequestComponent _attackRequestComponent;
        private AttackComponent _attackComponent;

        private void Awake()
        {
            _groundedComponent = GetComponent<GroundedComponent>();

            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetAction(Move);
            _moveRequestComponent.SetCondition(MoveCondition);
            _moveTransformComponent = GetComponent<MoveTransformComponent>();

            _jumpRequestComponent = GetComponent<JumpRequestComponent>();
            _jumpRequestComponent.SetAction(Jump);
            _jumpRequestComponent.SetCondition(JumpCondition);
            _impulseComponent = GetComponent<ImpulseComponent>();

            _healthComponent = GetComponent<HealthComponent>();

            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(Attack);
            _attackRequestComponent.SetCondition(AttackCondition);
            _attackComponent = GetComponent<AttackComponent>();
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;

        private void Jump(Vector3 direction) => _impulseComponent.ApplyImpulse(direction);

        private bool JumpCondition() => _groundedComponent.IsGrounded &&
                                        _healthComponent.IsAlive;

        private void Attack() => _attackComponent.Attack();

        private bool AttackCondition() => _healthComponent.IsAlive;
    }
}