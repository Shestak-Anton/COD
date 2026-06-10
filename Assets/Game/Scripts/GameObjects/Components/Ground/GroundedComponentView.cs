using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Ground
{
    public sealed class GroundedComponentView : MonoBehaviour
    {
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int IsFalling = Animator.StringToHash("IsFalling");

        [SerializeField] private Animator _animator;

        private GroundedComponent _groundedComponent;

        private void Awake() => _groundedComponent = GetComponentInParent<GroundedComponent>();

        private void Update()
        {
            _animator.SetBool(IsGrounded, _groundedComponent.IsGrounded);
            _animator.SetBool(IsFalling, !_groundedComponent.IsGrounded);
        }
    }
}