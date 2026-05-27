using UnityEngine;

namespace Game
{
    public sealed class DeadComponentView : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        
        private HealthComponent _healthComponent;

        private void Awake() => _healthComponent = GetComponentInParent<HealthComponent>();

        private void OnEnable() => _healthComponent.OnDied += OnDead;

        private void OnDisable() => _healthComponent.OnDied -= OnDead;

        private void OnDead() => _rigidbody.simulated = false;
    }
}