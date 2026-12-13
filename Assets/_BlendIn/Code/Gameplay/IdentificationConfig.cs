using UnityEngine;

namespace BlendIn.Gameplay
{
    /// <summary>
    /// Tunables for the IDENTIFY mechanic (spec section 7):
    /// correct → opponent eliminated + points; wrong → score penalty + longer cooldown,
    /// repeated failures can temporarily lock the ability.
    /// </summary>
    [CreateAssetMenu(fileName = "IdentificationConfig", menuName = "BLEND IN/Gameplay/Identification Config")]
    public sealed class IdentificationConfig : ScriptableObject
    {
        [Header("Rewards and penalties")]
        [Tooltip("Points for a correct identification (opponent eliminated).")]
        [Min(0)]
        [SerializeField] private int _correctIdentifyPoints = 300;

        [Tooltip("Points removed for a wrong identification (target was an NPC).")]
        [Min(0)]
        [SerializeField] private int _wrongIdentifyPenalty = 50;

        [Header("Cooldowns (seconds)")]
        [Tooltip("Cooldown after a correct identification.")]
        [Min(0f)]
        [SerializeField] private float _correctCooldownSeconds = 20f;

        [Tooltip("Cooldown after a wrong identification — longer, punishing spam.")]
        [Min(0f)]
        [SerializeField] private float _wrongCooldownSeconds = 45f;

        [Header("Lockout")]
        [Tooltip("Consecutive wrong attempts that trigger a temporary IDENTIFY lockout.")]
        [Min(1)]
        [SerializeField] private int _wrongAttemptsBeforeLockout = 3;

        [Tooltip("Lockout duration after too many wrong attempts, in seconds.")]
        [Min(0f)]
        [SerializeField] private float _lockoutSeconds = 60f;

        public int CorrectIdentifyPoints => _correctIdentifyPoints;
        public int WrongIdentifyPenalty => _wrongIdentifyPenalty;
        public float CorrectCooldownSeconds => _correctCooldownSeconds;
        public float WrongCooldownSeconds => _wrongCooldownSeconds;
        public int WrongAttemptsBeforeLockout => _wrongAttemptsBeforeLockout;
        public float LockoutSeconds => _lockoutSeconds;
    }
}
