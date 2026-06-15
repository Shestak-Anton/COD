using Game.Scripts.GameObjects.Components.Common;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Attack.View
{
    public abstract class BaseAttackComponentView<T> : MonoBehaviour where T : RequestComponent
    {
        private int AnimationId => Animator.StringToHash(AnimationName());

        [SerializeField] private Animator _animator;
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _clip;

        private T _requestComponent;

        private void Awake() => _requestComponent = GetComponentInParent<T>();

        private void OnEnable() => _requestComponent.OnAction += OnAction;

        private void OnDisable() => _requestComponent.OnAction -= OnAction;

        private void OnAction()
        {
            _animator.SetTrigger(AnimationId);
            _particleSystem.Play();
            if (_audioSource != null)
                _audioSource.PlayOneShot(_clip);
        }

        protected abstract string AnimationName();
    }
}