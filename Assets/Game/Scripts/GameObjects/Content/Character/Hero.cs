using UnityEngine;

namespace Game.Scripts.GameObjects.Content.Character
{
    [RequireComponent(
        typeof(MoveRequestComponent),
        typeof(MoveTransformComponent)
    )]
    public sealed class Hero : MonoBehaviour, IMoveAction
    {
        private MoveRequestComponent _moveRequestComponent;
        private MoveTransformComponent _moveTransformComponent;

        private void Awake()
        {
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
            _moveRequestComponent.SetAction(this);

            _moveTransformComponent = GetComponent<MoveTransformComponent>();
        }

        void IMoveAction.Invoke(Vector3 direction)
        {
            _moveTransformComponent.Move(direction);
        }
    }
}