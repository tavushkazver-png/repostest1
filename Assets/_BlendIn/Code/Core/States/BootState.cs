namespace BlendIn.Core.States
{
    /// <summary>
    /// Initial state. Runs any remaining one-time checks, then hands over to the
    /// main menu. Heavy work (config load, save migration) runs in the services'
    /// Initialize during GameBootstrap.Awake, before the machine starts.
    /// </summary>
    public sealed class BootState : IGameState
    {
        /// <inheritdoc />
        public GameStateId Id => GameStateId.Boot;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
        }

        /// <inheritdoc />
        public void Tick(GameContext context, float deltaTime)
        {
            // One-shot state: move on immediately.
            context.Services.Get<GameStateMachine>().TransitionTo(GameStateId.MainMenu);
        }

        /// <inheritdoc />
        public void Exit(GameContext context)
        {
        }
    }
}
