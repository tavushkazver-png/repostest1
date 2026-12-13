namespace BlendIn.Core
{
    /// <summary>
    /// Base contract for every game service. Services are plain classes owned by
    /// the <see cref="ServiceRegistry"/> instance created by <see cref="GameBootstrap"/> —
    /// no static globals for game state (spec section 40).
    /// </summary>
    public interface IService
    {
        /// <summary>Human-readable service name, used for diagnostics and init logs.</summary>
        string Name { get; }
    }

    /// <summary>
    /// A service that performs one-time setup when the game boots.
    /// <see cref="GameBootstrap"/> calls <see cref="Initialize"/> in registration order.
    /// </summary>
    public interface IInitializableService : IService
    {
        /// <summary>Called once during bootstrap, after all services are registered.</summary>
        void Initialize();
    }

    /// <summary>
    /// A service with per-frame logic. <see cref="GameBootstrap"/> drives <see cref="Tick"/>
    /// from MonoBehaviour.Update; services never inherit MonoBehaviour themselves so the
    /// update order stays explicit and testable.
    /// </summary>
    public interface ITickableService : IService
    {
        /// <summary>Called once per frame. <paramref name="deltaTime"/> is Time.deltaTime.</summary>
        void Tick(float deltaTime);
    }

    /// <summary>
    /// A service that must flush state and unsubscribe from events when a match ends
    /// or the game shuts down. Implement this to prevent cross-round leakage (spec section 41).
    /// </summary>
    public interface IResettableService : IService
    {
        /// <summary>Clears per-round state; called between matches and on shutdown.</summary>
        void Reset();
    }
}
