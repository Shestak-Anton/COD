using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Health.Dead
{
    public sealed class DestroyDeadComponentView : DeadComponentBase
    {
        [SerializeField] private GameObject _traget;

        protected override void OnDead() => Destroy(_traget);
    }
}