using System;
using BlendIn.Core;

namespace BlendIn.UI
{
    /// <summary>Top-level screens the UIService can show (spec sections 25–30).</summary>
    public enum ScreenId
    {
        /// <summary>Animated HOME page with coins/level (spec section 26).</summary>
        Home = 0,
        Play = 1,
        Loadout = 2,
        Upgrades = 3,
        Customization = 4,
        Maps = 5,
        Profile = 6,
        DailyMissions = 7,
        Settings = 8,
        HowToPlay = 9,
        /// <summary>Map voting carousel (spec section 29).</summary>
        MapVoting = 10,
        /// <summary>Real-progress loading screen (spec section 29).</summary>
        MatchLoading = 11,
        /// <summary>In-round HUD (spec section 28).</summary>
        Hud = 12,
        /// <summary>Animated results with nominations (spec section 30).</summary>
        Results = 13
    }

    /// <summary>
    /// Contract for screen presentation (spec section 40: UIService). UI is uGUI via
    /// code-driven builders in Phase 6; the service decouples game flow from visuals.
    /// </summary>
    public interface IUiService : IService
    {
        /// <summary>Screen currently on top; null during transitions.</summary>
        ScreenId? CurrentScreen { get; }

        /// <summary>Shows a screen; hiding all others in the stack.</summary>
        void Show(ScreenId screen);

        /// <summary>Hides the current screen.</summary>
        void Hide();
    }

    /// <summary>Phase 1 state tracker; the visual layer registers in Phase 6.</summary>
    public sealed class UiService : IUiService
    {
        /// <inheritdoc />
        public string Name => nameof(UiService);

        /// <inheritdoc />
        public ScreenId? CurrentScreen { get; private set; }

        /// <summary>Raised whenever the requested screen changes (visual layer listens).</summary>
        public event Action<ScreenId?> ScreenChanged;

        /// <inheritdoc />
        public void Show(ScreenId screen)
        {
            CurrentScreen = screen;
            ScreenChanged?.Invoke(screen);
        }

        /// <inheritdoc />
        public void Hide()
        {
            CurrentScreen = null;
            ScreenChanged?.Invoke(null);
        }
    }
}
