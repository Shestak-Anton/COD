using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Damage;
using Game.Scripts.GameObjects.Components.Health;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Trap
{
    [RequireComponent(typeof(ImpulseComponent))]
    [RequireComponent(typeof(HealthComponent), typeof(DamageDealerComponent))]
    [RequireComponent(typeof(CollisionAttackRequestComponent), typeof(AttackRequestComponent))]
    public sealed class Trap : MonoBehaviour
    {
        private AttackRequestComponent _attackRequestComponent;
        private DamageDealerComponent _damageDealerComponent;
        private HealthComponent _healthComponent;

        private void Awake()
        {
            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(Attack);
            
            _healthComponent = GetComponent<HealthComponent>();
            _damageDealerComponent = GetComponent<DamageDealerComponent>();
        }

        private void Attack(GameObject target)
        {
            if (!target.TryGetComponent<HealthComponent>(out var healthComponent)) return;
            _damageDealerComponent.Deal(healthComponent);
            _healthComponent.SetZero();
        }
    }
}