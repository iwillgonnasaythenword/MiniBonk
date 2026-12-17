using System;

namespace MiniBonk.Core.StateMachine
{
    public class StateMachine<TState> where TState : class, IGameState
    {
        public TState CurrentState { get; private set; }
        public event Action<TState, TState> OnStateChanged;

        private bool _isTransitioning;

        public void ChangeState(TState nextState)
        {
            if (nextState == null || nextState == CurrentState || _isTransitioning)
                return;

            _isTransitioning = true;
            TState previous = CurrentState;

            previous?.Exit();
            CurrentState = nextState;
            CurrentState.Enter();

            _isTransitioning = false;
            OnStateChanged?.Invoke(previous, CurrentState);
        }

        public void Tick(float unscaledDeltaTime, float deltaTime)
        {
            CurrentState?.Tick(unscaledDeltaTime, deltaTime);
        }
    }
}
