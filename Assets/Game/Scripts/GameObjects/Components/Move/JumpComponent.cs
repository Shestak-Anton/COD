using System;
using Game.Scripts.GameObjects.Components.Physics;
using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    public sealed class JumpComponent : MonoBehaviour
    {
        public event Action OnJump;

        [SerializeField] private ImpulseComponent _impulse;
        [SerializeField] private float _force;

        public void Jump(Vector3 direction)
        {
            _impulse.ApplyImpulse(direction * _force);
            OnJump?.Invoke();
        }
    }
}