using System;
using UnityEngine;

namespace Game
{
    public sealed class MoveRequestComponent : MonoBehaviour
    {
        public event Action<Vector3> OnMoved;

        public bool IsMoving => Time.time < _moveEndTime;

        [SerializeField, Min(0f)] private float _moveDuration = 0.1f;

        private Vector3 _moveDirection;
        private bool _moveRequired;
        private float _moveEndTime = float.NegativeInfinity;

        private IMoveAction _moveAction;
        private IMoveCondition _condition;

        public void SetAction(IMoveAction action) => _moveAction = action;
        public void SetCondition(IMoveCondition condition) => _condition = condition;

        public void Move(Vector3 direction)
        {
            if (direction.sqrMagnitude <= Mathf.Epsilon) return;

            _moveDirection = direction;
            _moveRequired = true;
        }

        private void FixedUpdate()
        {
            if (!_moveRequired) return;
            _moveRequired = false;

            if (_condition != null && !_condition.Evaluate()) return;

            _moveAction?.Invoke(_moveDirection);
            _moveEndTime = Time.time + _moveDuration;
            OnMoved?.Invoke(_moveDirection);
        }
    }

    public interface IMoveAction
    {
        void Invoke(Vector3 direction);
    }

    public interface IMoveCondition
    {
        bool Evaluate();
    }
}