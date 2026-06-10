using System;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Physics
{
    public sealed class TriggerCollidedTargetComponent : MonoBehaviour
    {
        [SerializeField] private TriggerComponent _triggerComponent;

        public event Action<GameObject> OnCollided;

        private GameObject _target;

        public bool TryGetTarget<T>(out T target) where T : Component
        {
            target = null;
            if (_target == null || !_target.TryGetComponent<T>(out var component)) return false;
            target = component;
            return true;
        }

        private void OnEnable()
        {
            _triggerComponent.OnEntered += OnEntered;
            _triggerComponent.OnExited += OnExited;
        }

        private void OnDisable()
        {
            _triggerComponent.OnEntered -= OnEntered;
            _triggerComponent.OnExited -= OnExited;
        }

        private void OnEntered(Collider2D other)
        {
            _target = other.gameObject;
            if (_target != null)
                OnCollided?.Invoke(_target);
        }

        private void OnExited(Collider2D other)
        {
            if (_target == other.gameObject)
                _target = null;
        }
    }
}