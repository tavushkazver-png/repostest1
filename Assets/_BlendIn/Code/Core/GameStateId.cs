namespace BlendIn.Core
{
    /// <summary>Top-level flow states of the game (spec section 40: GameStateMachine).</summary>
    public enum GameStateId
    {
        /// <summary>Initial state: run bootstrap diagnostics, register services, load config.</summary>
        Boot = 0,
        /// <summary>Premium 2D main menu (spec section 25).</summary>
        MainMenu = 1,
        /// <summary>Pre-match lobby: players joining, loadout, readiness.</summary>
        Lobby = 2,
        /// <summary>Map vote resolution and asynchronous scene load with real progress.</summary>
        MatchLoading = 3,
        /// <summary>Live round: missions, IDENTIFY, BLEND MODE, random events.</summary>
        Match = 4,
        /// <summary>Animated results screen and reward payout (spec section 30).</summary>
        Results = 5
    }

    /// <summary>A single state of the <see cref="GameStateMachine"/>.</summary>
    public interface IGameState
    {
        /// <summary>Which state this object represents.</summary>
        GameStateId Id { get; }

        /// <summary>Called once on entry. <paramref name="context"/> gives access to services.</summary>
        void Enter(GameContext context);

        /// <summary>Called every frame while this state is active.</summary>
        void Tick(GameContext context, float deltaTime);

        /// <summary>Called once on exit; release subscriptions and temp state here.</summary>
        void Exit(GameContext context);
    }
}
