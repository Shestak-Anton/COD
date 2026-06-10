using Game.Scripts.GameObjects.Components.Health;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Damage
{
    public sealed class TakeDamageComponentView : MonoBehaviour
    {
        [SerializeField] private TakeDamageColorComponent _takeDamageColorComponent;
        
        private HealthComponent _healthComponent;

        private void Awake() => _healthComponent = GetComponentInParent<HealthComponent>();

        private void OnEnable() => _healthComponent.OnHealthChanged += OnHealthChanged;

        private void OnDisable() => _healthComponent.OnHealthChanged -= OnHealthChanged;

        private void OnHealthChanged(float hp) => _takeDamageColorComponent.TakeDamage();
    }
}