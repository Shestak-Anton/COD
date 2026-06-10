using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    [RequireComponent(typeof(MoveRequestComponent))]
    [RequireComponent(typeof(DistancedTargetDetectorComponent))]
    public sealed class FollowerComponent : MonoBehaviour
    {
        [SerializeField] private float _stopDistance = 0.1f;

        private MoveRequestComponent _moveRequest;
        private DistancedTargetDetectorComponent _detector;
        private Transform _target;

        private void Awake()
        {
            _moveRequest = GetComponent<MoveRequestComponent>();
            _detector = GetComponent<DistancedTargetDetectorComponent>();
        }

        private void OnEnable()
        {
            _detector.TargetEntered += OnTargetEntered;
            _detector.TargetExited += OnTargetExited;
        }

        private void OnDisable()
        {
            _detector.TargetEntered -= OnTargetEntered;
            _detector.TargetExited -= OnTargetExited;
        }

        private void OnTargetEntered(Transform target)
        {
            _target = target;
        }

        private void OnTargetExited(Transform target)
        {
            if (target == _target)
                _target = null;
        }

        private void Update()
        {
            if (_target == null) return;
            var toTarget = _target.position - transform.position;
            if (toTarget.sqrMagnitude <= _stopDistance * _stopDistance) return;
            _moveRequest.Action(toTarget.normalized);
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            UnityEditor.Handles.color = Color.green;
            UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, _stopDistance);
#endif
        }
    }
}