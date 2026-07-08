using FlappyBird.Core.Configs;

namespace FlappyBird.Infrastructure.Configs
{
    public interface IConfigProvider
    {
        GameConfigRoot LoadAll();
    }
}
