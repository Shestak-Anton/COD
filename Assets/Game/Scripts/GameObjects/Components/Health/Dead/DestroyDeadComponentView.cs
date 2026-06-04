using UnityEngine;

namespace Game
{
    public sealed class DestroyDeadComponentView : DeadComponentBase
    {
        [SerializeField] private GameObject _traget;

        protected override void OnDead() => Destroy(_traget);
    }
}