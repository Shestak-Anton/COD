using Game.Scripts.GameObjects.Components.Attack;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Physics
{
    public sealed class BlowOnCollisionComponent : MonoBehaviour
    {
        [SerializeField] private CollisionComponent  _collisionComponent;
        [SerializeField] private BlowComponent _blowComponent;
        [SerializeField] private Vector2 _force = new(10, 1);

        private void OnEnable()
        {
            _collisionComponent.OnEntered += OnCollide;
        }

        private void OnDisable()
        {
            _collisionComponent.OnEntered -= OnCollide;
        }

        private void OnCollide(Collision2D other)
        {
            if (other.transform.TryGetComponent<ImpulseComponent>(out var impulseComponent))
            {
                _blowComponent.Attack(impulseComponent,_force);
            }
        }

    }
}