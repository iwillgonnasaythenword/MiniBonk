namespace MiniBonk.Core.StateMachine
{
    public interface IGameState
    {
        string StateName { get; }
        void Enter();
        void Tick(float unscaledDeltaTime, float deltaTime);
        void Exit();
    }
}
