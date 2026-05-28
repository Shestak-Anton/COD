using Game.Attack;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Character
{
    [RequireComponent(typeof(GroundedComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(JumpComponent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(BlowComponent))]
    public sealed class Hero : MonoBehaviour
    {
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private JumpRequestComponent _jumpRequestComponent;
        private JumpComponent _jumpComponent;

        private GroundedComponent _groundedComponent;

        private HealthComponent _healthComponent;

        private AttackRequestComponent _attackRequestComponent;
        private BlowComponent _blowComponent;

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
            _jumpComponent = GetComponent<JumpComponent>();

            _healthComponent = GetComponent<HealthComponent>();

            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(Attack);
            _attackRequestComponent.SetCondition(AttackCondition);
            _blowComponent = GetComponent<BlowComponent>();
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;

        private void Jump(Vector3 direction) => _jumpComponent.Jump(direction);

        private bool JumpCondition() => _groundedComponent.IsGrounded &&
                                        _healthComponent.IsAlive;

        private void Attack() => _blowComponent.Attack();

        private bool AttackCondition() => _healthComponent.IsAlive;
    }
}