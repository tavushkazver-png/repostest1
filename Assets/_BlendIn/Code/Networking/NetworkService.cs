using System;
using BlendIn.Core;

namespace BlendIn.Networking
{
    /// <summary>Connection modes from spec section 31.</summary>
    public enum NetworkSessionMode
    {
        /// <summary>Single player with AI opponents, no network (spec section 33).</summary>
        LocalPractice = 0,
        /// <summary>One player acts as the NGO host.</summary>
        Host = 1,
        /// <summary>Connects to a host as a client.</summary>
        Client = 2,
        /// <summary>Headless dedicated server build (spec section 44).</summary>
        DedicatedServer = 3
    }

    /// <summary>
    /// Parameters for starting a network session; mirrors the dedicated-server
    /// launch flags from spec section 44 (Port, Max Players, NPC Count, Map Rotation,
    /// Match Duration, Server Name).
    /// </summary>
    public sealed class NetworkSessionOptions
    {
        public NetworkSessionMode Mode { get; init; }
        public ushort Port { get; init; } = 7777;
        public int MaxPlayers { get; init; } = MatchRules.MaxPlayers;
        public int NpcCount { get; init; } = 100;
        public string[] MapRotation { get; init; } = Array.Empty<string>();
        public float MatchDurationSeconds { get; init; } = MatchRules.MaxDurationSeconds / 2f;
        public string ServerName { get; init; } = "BLEND IN Server";
        public string Address { get; init; } = string.Empty;
    }

    /// <summary>
    /// Contract for the network session (spec sections 31–32). Phase 1 defines the
    /// surface so game flow can already branch on session mode; the Netcode for
    /// GameObjects implementation (host-client, server authority, NPC ownership)
    /// arrives in Phase 3 behind this exact interface.
    /// </summary>
    public interface INetworkService : BlendIn.Core.IService
    {
        /// <summary>True while a session (host or client) is active.</summary>
        bool IsSessionActive { get; }

        /// <summary>Mode of the current session; LocalPractice when offline.</summary>
        NetworkSessionMode Mode { get; }

        /// <summary>Starts a session; throws on invalid options instead of failing silently.</summary>
        void StartSession(NetworkSessionOptions options);

        /// <summary>Ends the current session cleanly (disconnect clients, release transports).</summary>
        void EndSession();
    }

    /// <summary>
    /// Offline placeholder implementation used by Phase 1 (Practice mode groundwork).
    /// It validates options and keeps state, but opens no sockets — honest local-only
    /// behavior, replaced by the NGO transport in Phase 3.
    /// </summary>
    public sealed class NetworkService : INetworkService
    {
        /// <inheritdoc />
        public string Name => nameof(NetworkService);

        /// <inheritdoc />
        public bool IsSessionActive { get; private set; }

        /// <inheritdoc />
        public NetworkSessionMode Mode { get; private set; } = NetworkSessionMode.LocalPractice;

        /// <inheritdoc />
        public void StartSession(NetworkSessionOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (options.Mode == NetworkSessionMode.Host || options.Mode == NetworkSessionMode.Client
                || options.Mode == NetworkSessionMode.DedicatedServer)
                throw new NotSupportedException(
                    "Online sessions require the Netcode for GameObjects implementation (Phase 3). " +
                    "Only LocalPractice is available in Phase 1.");

            Mode = options.Mode;
            IsSessionActive = true;
        }

        /// <inheritdoc />
        public void EndSession()
        {
            IsSessionActive = false;
            Mode = NetworkSessionMode.LocalPractice;
        }
    }

    /// <summary>
    /// Lobby contract (spec section 31): player list, readiness, join/leave. NGO
    /// implementation in Phase 3; local lobby in Phase 2.
    /// </summary>
    public interface ILobbyService : BlendIn.Core.IService
    {
        /// <summary>Player ids currently in the lobby.</summary>
        System.Collections.Generic.IReadOnlyList<int> Players { get; }

        /// <summary>Adds a local player; returns false when the lobby is full.</summary>
        bool Join(int playerId);

        /// <summary>Removes a player from the lobby.</summary>
        void Leave(int playerId);
    }

    /// <summary>Local lobby used for Practice mode until Phase 3.</summary>
    public sealed class LobbyService : ILobbyService
    {
        private readonly List<int> _players = new List<int>();

        /// <inheritdoc />
        public string Name => nameof(LobbyService);

        /// <inheritdoc />
        public System.Collections.Generic.IReadOnlyList<int> Players => _players;

        /// <inheritdoc />
        public bool Join(int playerId)
        {
            if (_players.Contains(playerId))
                return false;
            if (_players.Count >= MatchRules.MaxPlayers)
                return false;
            _players.Add(playerId);
            return true;
        }

        /// <inheritdoc />
        public void Leave(int playerId) => _players.Remove(playerId);
    }

    /// <summary>
    /// Matchmaking contract (spec section 31: Host Game / Join Game / LAN / Direct Connect).
    /// Defined in Phase 1 for flow wiring; the discovery/browser implementation is Phase 3+.
    /// </summary>
    public interface IMatchmakingService : BlendIn.Core.IService
    {
        /// <summary>Sessions currently discoverable on the local network.</summary>
        System.Collections.Generic.IReadOnlyList<string> DiscoveredSessions { get; }
    }

    /// <summary>Phase 1 placeholder: no discovery yet, honest empty results.</summary>
    public sealed class MatchmakingService : IMatchmakingService
    {
        private static readonly string[] Empty = Array.Empty<string>();

        /// <inheritdoc />
        public string Name => nameof(MatchmakingService);

        /// <inheritdoc />
        public System.Collections.Generic.IReadOnlyList<string> DiscoveredSessions => Empty;
    }
}
