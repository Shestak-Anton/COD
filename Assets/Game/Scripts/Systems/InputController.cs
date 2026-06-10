using Game.Scripts.GameObjects.Components.Attack;
using Game.Scripts.GameObjects.Components.Move;
using UnityEngine;

namespace Game.Scripts.Systems
{
    public sealed class InputController : MonoBehaviour
    {
        [SerializeField] private GameObject _character;

        private MoveRequestComponent _moveRequestComponent;
        private JumpRequestComponent _jumpRequestComponent;
        private PunchAttackRequestComponent _punchAttackRequestComponent;
        private UppercutAttackRequestComponent _uppercutAttackRequestComponent;

        private void Awake()
        {
            _moveRequestComponent = _character.GetComponent<MoveRequestComponent>();
            _jumpRequestComponent = _character.GetComponent<JumpRequestComponent>();
            _punchAttackRequestComponent = _character.GetComponent<PunchAttackRequestComponent>();
            _uppercutAttackRequestComponent = _character.GetComponent<UppercutAttackRequestComponent>();
        }

        private void Update()
        {
            var direction = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
            if (direction.sqrMagnitude > 0f)
                _moveRequestComponent.Action(direction.normalized);

            if (Input.GetKey(KeyCode.Space))
                _jumpRequestComponent.Action(Vector3.up);

            if (Input.GetKey(KeyCode.Mouse0))
                _punchAttackRequestComponent.Action();

            if (Input.GetKey(KeyCode.Mouse1))
                _uppercutAttackRequestComponent.Action();
        }
    }
}