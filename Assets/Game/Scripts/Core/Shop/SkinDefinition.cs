namespace FlappyBird.Core.Shop
{
    public class SkinDefinition
    {
        public string Id { get; set; }
        public int Cost { get; set; }
        public string PrefabKey { get; set; }
        public string IconKey { get; set; }
        public bool IsDefault { get; set; }
    }
}
