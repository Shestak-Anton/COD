using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    [RequireComponent(typeof(MoveRequestComponent))]
    public class PatrolComponent : MonoBehaviour
    {
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private float _reachThreshold = 0.05f;

        private Transform _currentTarget;

        private MoveRequestComponent _moveRequestComponent;

        private void Awake()
        {
            _moveRequestComponent = GetComponent<MoveRequestComponent>();
        }

        private void Start()
        {
            _currentTarget = _pointB;
        }

        private void Update()
        {
            if (_currentTarget == null) return;

            var toTarget = _currentTarget.position - transform.position;
            if (toTarget.magnitude <= _reachThreshold)
            {
                SwitchTarget();
            }
            else
            {
                _moveRequestComponent.Action(toTarget.normalized);
            }
        }

        private void SwitchTarget() => _currentTarget = _currentTarget == _pointA ? _pointB : _pointA;
    }
}