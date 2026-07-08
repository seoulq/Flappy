namespace FlappyBird.Core.Signals
{
    public class ScoreChangedSignal { }
    public class PlayerDiedSignal { }
    public class GameStartedSignal { }
    public class CoinCollectedSignal 
    {
        public int Amount { get; set; }
    }
}