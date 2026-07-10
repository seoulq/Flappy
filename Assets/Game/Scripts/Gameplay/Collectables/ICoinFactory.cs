namespace FlappyBird.Gameplay.Collectables
{
    public interface ICoinFactory
    {
        Coin Create();
        void Recycle(Coin coin);
    }
}