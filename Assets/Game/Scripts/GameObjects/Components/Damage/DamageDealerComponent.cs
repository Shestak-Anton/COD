using Game.Scripts.GameObjects.Components.Health;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Damage
{
    public sealed class DamageDealerComponent : MonoBehaviour
    {
        [SerializeField] private int _damage = 1;
        
        public void Deal(HealthComponent healthComponent) => healthComponent.TakeDamage(_damage);
        
    }
}