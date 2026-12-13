using System;
using System.Collections.Generic;

namespace BlendIn.Core
{
    /// <summary>
    /// Everything a state may need: the typed service registry and the event bus.
    /// Passed explicitly to every state method so states never reach static globals.
    /// </summary>
    public sealed class GameContext
    {
        public GameContext(ServiceRegistry services, IEventBus events)
        {
            Services = services ?? throw new ArgumentNullException(nameof(services));
            Events = events ?? throw new ArgumentNullException(nameof(events));
        }

        public ServiceRegistry Services { get; }
        public IEventBus Events { get; }
    }

    /// <summary>
    /// Finite state machine driving the top-level game flow
    /// (Boot → MainMenu → Lobby → MatchLoading → Match → Results).
    /// Plain C# class — driven by <see cref="GameBootstrap"/> per frame.
    /// Illegal transitions are rejected instead of silently ignored.
    /// </summary>
    public sealed class GameStateMachine
    {
        private readonly Dictionary<GameStateId, IGameState> _states =
            new Dictionary<GameStateId, IGameState>();
        private readonly List<Transition> _allowedTransitions = new List<Transition>();

        /// <summary>Creates the machine and registers the legal top-level transitions.</summary>
        public GameStateMachine(GameContext context, IEnumerable<IGameState> states)
        {
            Context = context ?? throw new ArgumentNullException(nameof(context));
            if (states == null) throw new ArgumentNullException(nameof(states));

            foreach (IGameState state in states)
            {
                if (_states.ContainsKey(state.Id))
                    throw new InvalidOperationException($"Duplicate state id: {state.Id}");
                _states[state.Id] = state;
            }

            DefineTransitions();
            Current = GameStateId.Boot;
        }

        /// <summary>Service access handed to states on Enter/Tick/Exit.</summary>
        public GameContext Context { get; }

        /// <summary>Id of the active state.</summary>
        public GameStateId Current { get; private set; }

        /// <summary>Raised after every successful transition with (from, to).</summary>
        public event Action<GameStateId, GameStateId> StateEntered;

        private struct Transition
        {
            public Transition(GameStateId from, GameStateId to)
            {
                From = from;
                To = to;
            }

            public GameStateId From;
            public GameStateId To;
        }

        private void DefineTransitions()
        {
            Add(GameStateId.Boot, GameStateId.MainMenu);
            Add(GameStateId.MainMenu, GameStateId.Lobby);
            Add(GameStateId.Lobby, GameStateId.MatchLoading);
            Add(GameStateId.Lobby, GameStateId.MainMenu);
            Add(GameStateId.MatchLoading, GameStateId.Match);
            Add(GameStateId.MatchLoading, GameStateId.MainMenu);
            Add(GameStateId.Match, GameStateId.Results);
            Add(GameStateId.Match, GameStateId.MainMenu);
            Add(GameStateId.Results, GameStateId.MainMenu);
            Add(GameStateId.Results, GameStateId.Lobby);
        }

        private void Add(GameStateId from, GameStateId to) =>
            _allowedTransitions.Add(new Transition(from, to));

        /// <summary>True when moving from the current state to <paramref name="to"/> is legal.</summary>
        public bool CanTransition(GameStateId to)
        {
            foreach (Transition t in _allowedTransitions)
                if (t.From == Current && t.To == to)
                    return true;
            return false;
        }

        /// <summary>Runs Enter on the initial state (Boot). Call once after construction.</summary>
        public void Start()
        {
            IGameState state = RequireState(Current);
            state.Enter(Context);
            StateEntered?.Invoke(Current, Current);
        }

        /// <summary>Advances the machine when the transition is legal; throws otherwise.</summary>
        /// <exception cref="InvalidOperationException">Illegal transition attempted.</exception>
        public void TransitionTo(GameStateId to)
        {
            if (to == Current)
                return;
            if (!CanTransition(to))
                throw new InvalidOperationException(
                    $"Illegal state transition {Current} → {to}.");
            GameStateId from = Current;
            _states[from].Exit(Context);
            Current = to;
            _states[to].Enter(Context);
            StateEntered?.Invoke(from, to);
        }

        /// <summary>Ticks the active state. Call from GameBootstrap.Update.</summary>
        public void Tick(float deltaTime) =>
            _states[Current].Tick(Context, deltaTime);

        private IGameState RequireState(GameStateId id)
        {
            if (!_states.TryGetValue(id, out IGameState state))
                throw new InvalidOperationException($"State not registered: {id}");
            return state;
        }
    }
}
