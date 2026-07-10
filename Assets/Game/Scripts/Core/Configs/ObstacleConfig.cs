namespace FlappyBird.Core.Configs
{
    public class ObstacleConfig
    {
        public float SpawnInterval { get; set; }
        public float GapSize { get; set; }
        public float MinHeight { get; set; }
        public float MaxHeight { get; set; }
        public float DespawnDistanceBehind { get; set; }
        public float CoinSpawnChance { get; set; }
    }
}
