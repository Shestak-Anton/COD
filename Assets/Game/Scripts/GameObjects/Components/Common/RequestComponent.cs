using System;

namespace Game.Scripts.GameObjects.Components.Common
{

    public abstract class RequestComponent : RequestComponentBase
    {
        public event Action OnAction;

        private Action _action;

        public void SetAction(Action action) => _action = action;

        public void Action() => Request();

        protected override void Perform()
        {
            _action?.Invoke();
            OnAction?.Invoke();
        }
    }
    
    public abstract class RequestComponent<TActionData> : RequestComponentBase
    {
        public event Action<TActionData> OnAction;

        private TActionData _actionData;
        private Action<TActionData> _action;

        public void SetAction(Action<TActionData> action) => _action = action;

        public void Action(TActionData data)
        {
            _actionData = data;
            Request();
        }

        protected override void Perform()
        {
            _action?.Invoke(_actionData);
            OnAction?.Invoke(_actionData);
        }
    }
}