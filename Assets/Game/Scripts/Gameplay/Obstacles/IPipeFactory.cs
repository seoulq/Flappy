namespace FlappyBird.Gameplay.Obstacles
{
    public interface IPipeFactory
    {
        Pipe Create();
        void Recycle(Pipe pipe);
    }
}