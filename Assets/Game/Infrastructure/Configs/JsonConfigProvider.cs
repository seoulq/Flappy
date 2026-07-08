using System;
using FlappyBird.Core.Configs;
using Newtonsoft.Json;
using UnityEngine;

namespace FlappyBird.Infrastructure.Configs
{
    public class JsonConfigProvider : IConfigProvider
    {
        private const string ConfigsPath = "Configs";

        public GameConfigRoot LoadAll()
        {
            var root = new GameConfigRoot
            {
                Player = LoadSection<PlayerConfig>("player_config"),
                Obstacles = LoadSection<ObstacleConfig>("obstacles_config"),
                Background = LoadSection<BackgroundConfig>("background_config"),
                Economy = LoadSection<EconomyConfig>("economy_config"),
                Shop = LoadSection<ShopConfig>("shop_config"),
                Ads = LoadSection<AdsConfig>("ads_config")
            };

            return root;
        }

        private T LoadSection<T>(string fileName)
        {
            var path = $"{ConfigsPath}/{fileName}";
            var textAsset = Resources.Load<TextAsset>(path);

            if (textAsset == null)
            {
                throw new InvalidOperationException(
                    $"Config file not found at Resources/{path}. " +
                    $"Ensure the JSON file exists at Assets/Resources/{path}.json");
            }

            return JsonConvert.DeserializeObject<T>(textAsset.text);
        }
    }
}
