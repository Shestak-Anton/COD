using System;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Physics
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class DistancedTargetDetectorComponent : MonoBehaviour
    {
        [SerializeField] private float _distance = 1f;
        [SerializeField] private string _targetTag = "Default";
        [SerializeField] private Color _color = Color.hotPink;
 
        public event Action<Transform> TargetEntered;
        public event Action<Transform> TargetExited;
 
        private CircleCollider2D _trigger;
 
        private void Awake()
        {
            _trigger = GetComponent<CircleCollider2D>();
            _trigger.isTrigger = true;
            _trigger.radius = _distance;
        }
 
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag(_targetTag)) return;
            TargetEntered?.Invoke(other.transform);
        }
 
        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag(_targetTag)) return;
            TargetExited?.Invoke(other.transform);
        }
 
        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            UnityEditor.Handles.color = _color;
            UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, _distance);
#endif
        }
    }

}