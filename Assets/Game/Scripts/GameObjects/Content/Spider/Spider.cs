using Game.Attack;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Spider
{
    public sealed class Spider : MonoBehaviour
    {
        private PunchAttackRequestComponent _attackRequestComponent;

        private void Awake()
        {

            _attackRequestComponent = GetComponent<PunchAttackRequestComponent>();
        }

        private void DealDamage(HealthComponent healthComponent)
        {
            
        }
    }
}