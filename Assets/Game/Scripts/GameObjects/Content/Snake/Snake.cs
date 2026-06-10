using Game.Attack;
using Game.Scripts.GameObjects.Content.Trap;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Snake
{
    [RequireComponent(typeof(MoveRequestComponent), typeof(MoveTransformComponent))]
    [RequireComponent(typeof(HealthComponent), typeof(DamageDealerComponent))]
    [RequireComponent(typeof(GroundedComponent))]
    [RequireComponent(typeof(FollowerComponent))]
    [RequireComponent(typeof(AttackRequestComponent), typeof(CollisionAttackRequestComponent), typeof(BlowComponent))]
    public sealed class Snake : MonoBehaviour
    {
        [SerializeField] private Vector2 _punchForces = new(3f, 10f);

        private MoveTransformComponent _moveTransformComponent;
        private MoveRequestComponent _moveRequestComponent;

        private HealthComponent _healthComponent;
        private DamageDealerComponent _damageDealerComponent;

        private AttackRequestComponent _attackRequestComponent;
        private BlowComponent _blowComponent;

        private void Awake()
        {
            _moveTransformComponent = GetComponent<MoveTransformComponent>();
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetAction(Move);
            _moveRequestComponent.SetCondition(MoveCondition);

            _healthComponent = GetComponent<HealthComponent>();
            _damageDealerComponent = GetComponent<DamageDealerComponent>();

            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _attackRequestComponent.SetAction(DealDamage);
            _blowComponent = GetComponent<BlowComponent>();
        }

        private void Move(Vector3 direction) => _moveTransformComponent.Move(direction);

        private bool MoveCondition() => _healthComponent.IsAlive;

        private void DealDamage(GameObject target)
        {
            if (target.TryGetComponent<HealthComponent>(out var healthComponent))
                _damageDealerComponent.Deal(healthComponent);
            if (target.TryGetComponent<ImpulseComponent>(out var impulseComponent))
                _blowComponent.Attack(impulseComponent, _punchForces);
        }
    }
}