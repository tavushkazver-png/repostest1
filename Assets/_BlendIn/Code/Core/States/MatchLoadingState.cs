namespace BlendIn.Core.States
{
    /// <summary>
    /// Map vote resolution and real asynchronous scene load with progress
    /// (spec section 29). Exposes the chosen map to the loading screen through
    /// <see cref="SelectedMapName"/>.
    /// </summary>
    public sealed class MatchLoadingState : IGameState
    {
        /// <summary>Name of the map scene chosen by MapService voting.</summary>
        public string SelectedMapName { get; private set; } = SceneNames.MainMenu;

        /// <inheritdoc />
        public GameStateId Id => GameStateId.MatchLoading;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
            // Phase 2: run the map voting countdown, then kick SceneLoadingService
            // and report real progress to the loading screen (spec section 29).
        }

        /// <inheritdoc />
        public void Tick(GameContext context, float deltaTime)
        {
        }

        /// <inheritdoc />
        public void Exit(GameContext context)
        {
            SelectedMapName = SceneNames.MainMenu;
        }
    }
}
