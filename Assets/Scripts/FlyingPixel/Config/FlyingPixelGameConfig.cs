using System.Collections.Generic;
using Game.Config;

namespace FlyingPixel.Config
{
    public sealed class FlyingPixelGameConfig : GameConfig
    {
        public bool AudioEnabledByDefault;

        public int StartCoins;
        public int StartDiamonds;
        
        public List<ConfigSkin> BodySkins;
        public List<ConfigSkin> EyesSkins;
        public List<ConfigSkin> MouthSkins;

        public float HorizontalSpeed;
        public float VerticalFrequency;
        
        public int PickupCoinsAmount;
        public int PickupDiamondsAmount;
    }

    public sealed class ConfigSkin
    {
        public string Id;
        public int Price;

        public bool IsDefault()
        {
            return Price == 0;
        }
    }
}
