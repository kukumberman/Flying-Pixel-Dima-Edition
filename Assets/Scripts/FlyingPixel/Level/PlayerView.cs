using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class PlayerView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _imgBody;
        [SerializeField] private SpriteRenderer _imgEyes;
        [SerializeField] private SpriteRenderer _imgMouth;
        [SerializeField] private SpriteRenderer _imgShadow;

        public void UpdateSkin(Sprite body, Sprite eyes, Sprite mouth)
        {
            _imgBody.sprite = body;
            _imgEyes.sprite = eyes;
            _imgMouth.sprite = mouth;
            _imgShadow.sprite = body;
        }
    }
}
