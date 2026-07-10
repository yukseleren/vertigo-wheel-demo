namespace WheelGame.Core
{
    /// <summary>
    /// One state of the game flow (State pattern). States receive control in
    /// <see cref="Enter"/> and must clean up all subscriptions in <see cref="Exit"/>.
    /// </summary>
    public interface IGameState
    {
        void Enter();
        void Exit();
    }
}
