using UnityEngine;

namespace Game.Scripts.Systems
{
    public sealed class MoveController : MonoBehaviour
    {
        [SerializeField] private GameObject _character;

        private MoveRequestComponent _moveRequestComponent;

        private void Awake()
        {
            _moveRequestComponent = _character.GetComponent<MoveRequestComponent>();
        }

        private void Update()
        {
            var direction = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (direction.sqrMagnitude > 0f)
                _moveRequestComponent.Move(direction.normalized);
        }
    }
}