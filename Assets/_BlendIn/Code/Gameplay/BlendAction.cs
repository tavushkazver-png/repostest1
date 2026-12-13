namespace BlendIn.Gameplay
{
    /// <summary>
    /// Disguise actions a player can perform in BLEND MODE (spec section 11).
    /// NPCs use the same interactive points and animations.
    /// </summary>
    public enum BlendAction
    {
        None = 0,
        LookAtPhone = 1,
        SitOnBench = 2,
        DrinkCoffee = 3,
        LookAtShopWindow = 4,
        ReadNewspaper = 5,
        StudyInfoBoard = 6,
        TalkWithNpc = 7,
        FollowShortRoute = 8,
        WaitInQueue = 9
    }
}
