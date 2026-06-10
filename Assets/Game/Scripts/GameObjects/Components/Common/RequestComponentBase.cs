using System;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Common
{
    public abstract class RequestComponentBase : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _delay;
        [SerializeField, Min(0f)] private float _cooldown;

        public bool IsInAction { get; private set; }
        public bool IsInCooldown => Time.time < _cooldownEndTime;

        private float _actionExecutionTime = float.PositiveInfinity;
        private float _cooldownEndTime = float.NegativeInfinity;
        private bool _actionPending;

        private Func<bool> _condition;

        public void SetCondition(Func<bool> condition) => _condition = condition;

        protected void Request()
        {
            if (_actionPending || IsInCooldown) return;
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

            Perform();
            _cooldownEndTime = Time.time + _cooldown;
            IsInAction = true;
        }

        protected abstract void Perform();
    }
}