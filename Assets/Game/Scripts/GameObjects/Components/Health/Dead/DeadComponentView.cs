using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Health.Dead
{
    public sealed class DeadComponentView : DeadComponentBase
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private string _animationName;
        [SerializeField] private Animator _animator;

        protected override void OnDead()
        {
            _rigidbody.simulated = false;
            _animator.SetTrigger(_animationName);
        }
    }
}