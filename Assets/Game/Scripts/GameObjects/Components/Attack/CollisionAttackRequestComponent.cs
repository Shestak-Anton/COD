using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Attack
{
    [RequireComponent(typeof(AttackRequestComponent), typeof(CollisionComponent))]
    public sealed class CollisionAttackRequestComponent : MonoBehaviour
    {
        private CollisionComponent _collisionComponent;
        private AttackRequestComponent _attackRequestComponent;

        private void Awake()
        {
            _attackRequestComponent = GetComponent<AttackRequestComponent>();
            _collisionComponent = GetComponent<CollisionComponent>();
        }

        private void OnEnable()
        {
            _collisionComponent.OnEntered += OnTriggerCollided;
        }

        private void OnDisable()
        {
            _collisionComponent.OnEntered -= OnTriggerCollided;
        }

        private void OnTriggerCollided(Collision2D collision2D)
        {
            if (collision2D.gameObject != null)
                _attackRequestComponent.Action(collision2D.gameObject);
        }
    }
}