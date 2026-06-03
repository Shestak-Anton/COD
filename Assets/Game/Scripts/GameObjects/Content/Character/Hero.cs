using Game.Attack;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Character
{
    [RequireComponent(typeof(GroundedComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(JumpRequestComponent), typeof(JumpComponent))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(PunchAttackRequestComponent), typeof(BlowComponent))]
    [RequireComponent(typeof(UppercutAttackRequestComponent))]
    public sealed class Hero : MonoBehaviour
    {
        [SerializeField] private Vector2 _punchForces = new(10f, 2f);
        [SerializeField] private Vector2 _uppercutForces = new(1f, 10f);

        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private JumpRequestComponent _jumpRequestComponent;
        private JumpComponent _jumpComponent;

        private GroundedComponent _groundedComponent;

        private HealthComponent _healthComponent;

        private PunchAttackRequestComponent _punchAttackRequestComponent;
        private UppercutAttackRequestComponent _uppercutAttackRequestComponent;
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

            _punchAttackRequestComponent = GetComponent<PunchAttackRequestComponent>();
            _punchAttackRequestComponent.SetAction(PunchAttack);
            _punchAttackRequestComponent.SetCondition(PunchAttackCondition);
            _uppercutAttackRequestComponent = GetComponent<UppercutAttackRequestComponent>();
            _uppercutAttackRequestComponent.SetAction(UppercutAttack);
            _uppercutAttackRequestComponent.SetCondition(UppercutAttackCondition);
            _blowComponent = GetComponent<BlowComponent>();
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;

        private void Jump(Vector3 direction) => _jumpComponent.Jump(direction);

        private bool JumpCondition() => _groundedComponent.IsGrounded &&
                                        _healthComponent.IsAlive;

        private void PunchAttack() => _blowComponent.Attack(_punchForces);

        private bool PunchAttackCondition() => _healthComponent.IsAlive;

        private void UppercutAttack() => _blowComponent.Attack(_uppercutForces);

        private bool UppercutAttackCondition() => _healthComponent.IsAlive;
    }
}