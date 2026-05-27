using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Character
{
    [RequireComponent(typeof(GroundedComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(JumpComponent))]
    [RequireComponent(typeof(HealthComponent))]
    public sealed class Hero : MonoBehaviour
    {
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private JumpRequestComponent _jumpRequestComponent;
        private JumpComponent _jumpComponent;

        private GroundedComponent _groundedComponent;

        private HealthComponent _healthComponent;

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
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;

        private void Jump(Vector3 direction) => _jumpComponent.Jump(direction);

        private bool JumpCondition() => _groundedComponent.IsGrounded &&
                                        _healthComponent.IsAlive;
    }
}