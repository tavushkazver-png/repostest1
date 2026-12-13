namespace BlendIn.Core.States
{
    /// <summary>
    /// Premium 2D main menu (spec section 25). The UI layer subscribes to state
    /// transitions and shows the HOME screen; this state owns no visuals itself.
    /// </summary>
    public sealed class MainMenuState : IGameState
    {
        /// <inheritdoc />
        public GameStateId Id => GameStateId.MainMenu;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
            // Phase 6 wires the animated 2D menu here; the loading of the MainMenu
            // scene is performed by SceneLoadingService from the Bootstrap flow.
        }

        /// <inheritdoc />
        public void Tick(GameContext context, float deltaTime)
        {
        }

        /// <inheritdoc />
        public void Exit(GameContext context)
        {
        }
    }
}
