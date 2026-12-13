using UnityEngine;

namespace BlendIn.Economy
{
    /// <summary>
    /// Configurable economy values (spec section 24: "Экономика должна быть
    /// конфигурируемой"). One asset in <c>Config/</c> created by the Editor generator.
    /// </summary>
    [CreateAssetMenu(fileName = "EconomyConfig", menuName = "BLEND IN/Economy/Economy Config")]
    public sealed class EconomyConfig : ScriptableObject
    {
        [Header("Match rewards (spec section 24)")]
        [SerializeField] private long _coinsPerWin = 300;
        [SerializeField] private long _coinsPerMatchCompleted = 50;
        [SerializeField] private long _coinsPerMission = 40;
        [SerializeField] private long _coinsPerCorrectIdentification = 60;

        [SerializeField] private long _xpPerWin = 400;
        [SerializeField] private long _xpPerMatchCompleted = 100;
        [SerializeField] private long _xpPerMission = 120;
        [SerializeField] private long _xpPerCorrectIdentification = 150;
        [SerializeField] private long _xpPerSurvivedMatch = 80;

        [Header("IDENTIFY penalty (mirrors IdentificationConfig)")]
        [SerializeField] private int _wrongIdentifyScorePenalty = 50;

        public long CoinsPerWin => _coinsPerWin;
        public long CoinsPerMatchCompleted => _coinsPerMatchCompleted;
        public long CoinsPerMission => _coinsPerMission;
        public long CoinsPerCorrectIdentification => _coinsPerCorrectIdentification;

        public long XpPerWin => _xpPerWin;
        public long XpPerMatchCompleted => _xpPerMatchCompleted;
        public long XpPerMission => _xpPerMission;
        public long XpPerCorrectIdentification => _xpPerCorrectIdentification;
        public long XpPerSurvivedMatch => _xpPerSurvivedMatch;

        public int WrongIdentifyScorePenalty => _wrongIdentifyScorePenalty;
    }
}
