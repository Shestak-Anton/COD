using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Health;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Damage
{
    [RequireComponent(typeof(DamageDealerComponent), typeof(BlowComponent))]
    public sealed class MeleeAttackComponent : MonoBehaviour
    {
        [SerializeField] private Vector2 _force = new(1f, 1f);

        private DamageDealerComponent _damageDealerComponent;
        private BlowComponent _blowComponent;

        private void Awake()
        {
            _damageDealerComponent = GetComponent<DamageDealerComponent>();
            _blowComponent = GetComponent<BlowComponent>();
        }

        public void Attack(GameObject target)
        {
            if (target.TryGetComponent<HealthComponent>(out var healthComponent))
            {
                _damageDealerComponent.Deal(healthComponent);
            }

            if (target.TryGetComponent<ImpulseComponent>(out var impulseComponent))
            {
                _blowComponent.Attack(impulseComponent, _force);
            }
        }
    }
}