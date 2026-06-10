using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Look
{
    [RequireComponent(typeof(LookComponent))]
    [RequireComponent(typeof(DistancedTargetDetectorComponent))]
    public sealed class LookDistancedTargetComponent : MonoBehaviour
    {
        private LookComponent _lookComponent;
        private DistancedTargetDetectorComponent _detector;
        private Transform _target;

        private void Awake()
        {
            _lookComponent = GetComponent<LookComponent>();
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

        private void LateUpdate()
        {
            if (_target != null)
                _lookComponent.Look(_target);
        }
    }
}