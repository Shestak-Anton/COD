using Game.Attack;
using Game.Scripts.GameObjects.Content.Trap;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Spider
{
    [RequireComponent(typeof(GroundedComponent), typeof(ImpulseComponent), typeof(ExtraGravityComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(CollisionAttackRequestComponent))]
    [RequireComponent(typeof(HealthComponent), typeof(DamageDealerComponent))]
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent), typeof(PatrolComponent))]
    public sealed class Spider : MonoBehaviour
    {
        [SerializeField] private Vector2 _punchForces = new(10f, 1f);
        
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private AttackRequestComponent _attackRequestComponent;
        private HealthComponent _healthComponent;
        private DamageDealerComponent _damageDealerComponent;
        private GroundedComponent _groundedComponent;

        private void Awake()
        {
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetCondition(MoveConditions);
            _moveRequestComponent.SetAction(Move);

            _moveTransformComponent = GetComponent<MoveTransformComponent>();

            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(DealDamage);
            
            _healthComponent = GetComponent<HealthComponent>();
            _damageDealerComponent = GetComponent<DamageDealerComponent>();
            _groundedComponent = GetComponent<GroundedComponent>();
        }

        private void DealDamage(GameObject target)
        {
            if (target.TryGetComponent<HealthComponent>(out var healthComponent))
            {
                _damageDealerComponent.Deal(healthComponent);
            }
            
            if (target.TryGetComponent<ImpulseComponent>(out var impulseComponent))
            {
                impulseComponent.ApplyImpulse(_punchForces);
            }
        }

        private bool MoveConditions() => _healthComponent.IsAlive && _groundedComponent.IsGrounded;
        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);
    }
}