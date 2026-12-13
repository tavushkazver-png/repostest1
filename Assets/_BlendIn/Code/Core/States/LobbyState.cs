namespace BlendIn.Core.States
{
    /// <summary>
    /// Pre-match lobby: players join, configure loadout and mark readiness.
    /// Phase 1 keeps a local single-player lobby; Phase 3 replaces it with the
    /// NGO-backed host/client lobby behind <c>BlendIn.Networking.ILobbyService</c>.
    /// </summary>
    public sealed class LobbyState : IGameState
    {
        /// <inheritdoc />
        public GameStateId Id => GameStateId.Lobby;

        /// <inheritdoc />
        public void Enter(GameContext context)
        {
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
