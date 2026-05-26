using UnityEngine;

namespace Game
{
    public sealed class ScaleLookAtComponentView : MonoBehaviour
    {
        private MoveRequestComponent _moveRequestComponent;

        private float _initialX;

        private void Awake()
        {
            _initialX = transform.localScale.x;
            _moveRequestComponent = GetComponentInParent<MoveRequestComponent>();
            _moveRequestComponent.OnMoved += OnMoveDirection;
        }

        private void OnDisable()
        {
            _moveRequestComponent.OnMoved -= OnMoveDirection;
        }

        private void OnMoveDirection(Vector3 direction)
        {
            var xDirection = direction.x > 0f ? _initialX : -_initialX;
            var scale = transform.localScale;
            scale.x = xDirection;
            transform.localScale = scale;
        }
    }
}