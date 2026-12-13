namespace BlendIn.Core
{
    /// <summary>
    /// Canonical scene file names (files under <c>Assets/_BlendIn/Scenes/</c>).
    /// Keep in sync with the Editor scene generator and Build Settings list;
    /// <see cref="BlendIn.Editor.BlendInSceneGenerator"/> generates all of them.
    /// </summary>
    public static class SceneNames
    {
        public const string Bootstrap = "Bootstrap";
        public const string MainMenu = "MainMenu";
        public const string Lobby = "Lobby";
        public const string Tutorial = "Tutorial";
        public const string Practice = "Practice";
        public const string Metro = "Metro";
        public const string ShoppingMall = "ShoppingMall";
        public const string Museum = "Museum";
        public const string Airport = "Airport";
        public const string CitySquare = "CitySquare";
        public const string GrandHotel = "GrandHotel";

        /// <summary>All scene names in intended Build Settings order.</summary>
        public static readonly string[] All =
        {
            Bootstrap, MainMenu, Lobby, Tutorial, Practice,
            Metro, ShoppingMall, Museum, Airport, CitySquare, GrandHotel
        };
    }
}
