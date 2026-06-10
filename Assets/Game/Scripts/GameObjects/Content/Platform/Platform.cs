using Game.Scripts.GameObjects.Components.Move;
using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Platform
{
    [RequireComponent(typeof(PatrolComponent), typeof(MoveTransformComponent), typeof(MoveRequestComponent))]
    public sealed class Platform : MonoBehaviour
    {
        private MoveRequestComponent _moveRequest;
        private MoveTransformComponent _moveTransformComponent;

        private void Awake()
        {
            _moveTransformComponent = GetComponent<MoveTransformComponent>();
            _moveRequest = GetComponent<MoveRequestComponent>();
            _moveRequest.SetAction(Move);
        }

        private void Move(Vector3 direction)
        {
            _moveTransformComponent.Move(direction);
        }
    }
}