using System;
using UnityEngine;

namespace Game
{
    public abstract class RequestComponent<TActionData> : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _delay;
        [SerializeField, Min(0f)] private float _cooldown;

        public event Action<TActionData> OnAction;
        public bool IsInAction { private set; get; }
        public bool IsInCooldown => Time.time < _cooldownEndTime;

        private float _actionEndTime = float.NegativeInfinity;
        private float _actionExecutionTime = float.PositiveInfinity;
        private float _cooldownEndTime = float.NegativeInfinity;
        private TActionData _actionData;
        private bool _actionPending;

        private Action<TActionData> _action;
        private Func<bool> _condition;

        public void SetAction(Action<TActionData> action) => _action = action;
        public void SetCondition(Func<bool> condition) => _condition = condition;

        public void Action(TActionData data)
        {
            if (_actionPending || IsInCooldown) return;

            _actionData = data;
            _actionPending = true;
            _actionExecutionTime = Time.time + _delay;
        }

        private void FixedUpdate()
        {
            IsInAction = false;

            if (!_actionPending) return;
            if (Time.time < _actionExecutionTime) return;

            _actionPending = false;

            if (_condition?.Invoke() == false) return;

            _action?.Invoke(_actionData);
            _cooldownEndTime = Time.time + _cooldown;
            OnAction?.Invoke(_actionData);
            IsInAction = true;
        }
    }
}