using Game.Scripts.GameObjects.Components.Look;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    [RequireComponent(typeof(LookComponent))]
    public sealed class LookToMoveComponentView : MonoBehaviour
    {
        private LookComponent _lookComponent;
        private MoveRequestComponent _moveRequestComponent;

        private void Awake()
        {
            _lookComponent = GetComponent<LookComponent>();
            _moveRequestComponent = GetComponentInParent<MoveRequestComponent>();
        }

        private void OnEnable() => _moveRequestComponent.OnAction += OnMoveDirection;

        private void OnDisable() => _moveRequestComponent.OnAction -= OnMoveDirection;

        private void OnMoveDirection(Vector3 direction) => _lookComponent.Look(direction.x);
    }
}