namespace FlappyBird.Core.Configs
{
    public class GameConfigRoot
    {
        public PlayerConfig Player { get; set; }
        public ObstacleConfig Obstacles { get; set; }
        public BackgroundConfig Background { get; set; }
        public EconomyConfig Economy { get; set; }
        public ShopConfig Shop { get; set; }
        public AdsConfig Ads { get; set; }
    }
}
