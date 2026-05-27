using UnityEngine;

namespace Game.Attack
{
    public sealed class AttackComponentView : MonoBehaviour
    {
        private static readonly int BlockForward = Animator.StringToHash("BlowForward");
        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _particleSystem;

        private AttackRequestComponent _attackRequestComponent;

        private void Awake() => _attackRequestComponent = GetComponentInParent<AttackRequestComponent>();

        private void OnEnable() => _attackRequestComponent.OnAction += OnAttack;

        private void OnDisable() => _attackRequestComponent.OnAction -= OnAttack;

        private void OnAttack()
        {
            _animator.SetTrigger(BlockForward);
            _particleSystem.Play();
        }
    }
}