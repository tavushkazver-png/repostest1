using BlendIn.Core;

namespace BlendIn.Input
{
    /// <summary>
    /// Logical game actions mapped in the Input System asset
    /// (<c>Assets/_BlendIn/Config/blend_in_controls.inputactions</c>, created in Phase 2
    /// with the player controller). Keyboard+mouse first; gamepad comes with accessibility.
    /// </summary>
    public enum GameAction
    {
        Move = 0,
        Look = 1,
        Interact = 2,
        Identify = 3,
        BlendMode = 4,
        Ability1 = 5,
        Ability2 = 6,
        Pause = 7
    }

    /// <summary>
    /// Contract for reading logical input (spec section 40: InputService). Unity's
    /// Input System package is referenced in the manifest; the runtime wiring
    /// (PlayerInput, rebinding, buffering) is Phase 2.
    /// </summary>
    public interface IInputService : IService
    {
        /// <summary>True while the action is held this frame.</summary>
        bool IsHeld(GameAction action);

        /// <summary>True on the frame the action was pressed.</summary>
        bool WasPressed(GameAction action);

        /// <summary>Enables or disables gameplay input (menus vs. round).</summary>
        void SetEnabled(bool enabled);
    }

    /// <summary>Phase 1 stub: reports all input as inactive until Phase 2 wires the Input System.</summary>
    public sealed class InputService : IInputService
    {
        /// <inheritdoc />
        public string Name => nameof(InputService);

        /// <inheritdoc />
        public bool IsHeld(GameAction action) => false;

        /// <inheritdoc />
        public bool WasPressed(GameAction action) => false;

        /// <inheritdoc />
        public void SetEnabled(bool enabled)
        {
            // Phase 2: toggles the PlayerInput action map.
        }
    }
}
