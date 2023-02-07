using Game.Managers;
using UnityEngine;

namespace FlyingPixel.Managers
{
    public sealed class FlyingPixelSpriteManager : SpriteManager
    {
        public Sprite GetAudioIconSprite(bool active)
        {
            var key = active ? "music_on" : "music_off";
            return GetSprite(key);
        }
    }
}
