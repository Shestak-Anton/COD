using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    [RequireComponent(typeof(JumpRequestComponent), typeof(CollisionComponent))]
    public sealed class CollisionJumpRequestComponent : MonoBehaviour
    {
        private CollisionComponent _collisionComponent;
        private JumpRequestComponent _jumpRequestComponent;

        private void Awake()
        {
            _jumpRequestComponent = GetComponent<JumpRequestComponent>();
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
                _jumpRequestComponent.Action(Vector2.up);
        }
    }
}