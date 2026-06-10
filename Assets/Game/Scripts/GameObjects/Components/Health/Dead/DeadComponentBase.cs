using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Health.Dead
{
    public abstract class DeadComponentBase : MonoBehaviour
    {
        private HealthComponent _healthComponent;

        private void Awake() => _healthComponent = GetComponentInParent<HealthComponent>();

        private void OnEnable() => _healthComponent.OnDied += OnDead;

        private void OnDisable() => _healthComponent.OnDied -= OnDead;

        protected abstract void OnDead();
    }
}