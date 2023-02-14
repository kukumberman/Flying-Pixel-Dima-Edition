using System.Linq;
using System.Collections.Generic;
using Game.Config;
using Game.Domain;
using FlyingPixel.Config;
using UnityEngine;

namespace FlyingPixel
{
    public sealed class FlyingPixelGameModel : GameModel
    {
        public bool AudioEnabled;

        public int Coins;
        public int Diamonds;

        public int MaxScore;

        public string SelectedBody;
        public string SelectedEyes;
        public string SelectedMouth;

        public List<string> BodyIds;
        public List<string> EyesIds;
        public List<string> MouthIds;

        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not FlyingPixelGameConfig config)
            {
                Debug.LogError("[FlyingPixelGameModel] requires [GameConfig] of type [FlyingPixelGameConfig]");

                return;
            }

            AudioEnabled = config.AudioEnabledByDefault;

            Coins = config.StartCoins;
            Diamonds = config.StartDiamonds;

            BodyIds = new List<string>(SelectDefaultSkinsIds(config.BodySkins));
            EyesIds = new List<string>(SelectDefaultSkinsIds(config.EyesSkins));
            MouthIds = new List<string>(SelectDefaultSkinsIds(config.MouthSkins));

            SelectedBody = BodyIds[0];
            SelectedEyes = EyesIds[0];
            SelectedMouth = MouthIds[0];
        }

        private static IEnumerable<string> SelectDefaultSkinsIds(IEnumerable<ConfigSkin> skins)
        {
            return skins.Where(skin => skin.IsDefault()).Select(skin => skin.Id);
        }
    }
}
