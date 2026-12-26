using System;
using System.Collections.Generic;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy
{
    public class StateMachine
    {
        private IState _currentState;

        private Dictionary<Type, IState> _states;

        public IState CurrentState => _currentState;

        public void AddState(IState state)
        {
            _states.Add(GetType(), state);
        }

        public void SetState<T>() where T : IState
        {
            var type = typeof(T);

            if (CurrentState != null && CurrentState.GetType() == type)
            {
                return;
            }

            if (_states.TryGetValue(type, out var newState))
            {
                _currentState?.Exit();
                _currentState = newState;
                _currentState.Enter();
            }
        }

        public void Update()
        {
            _currentState?.Update();
        }

        public void Reset()
        {
            _currentState?.Exit();
            _currentState = null;
        }
    }
}
