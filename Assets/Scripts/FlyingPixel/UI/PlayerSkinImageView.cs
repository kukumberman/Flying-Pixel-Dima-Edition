using UnityEngine;
using UnityEngine.UI;

namespace FlyingPixel.UI
{
    public sealed class PlayerSkinImageView : MonoBehaviour
    {
        [SerializeField] private Image _imgBody;
        [SerializeField] private Image _imgEyes;
        [SerializeField] private Image _imgMouth;

        public void UpdateSkin(Sprite body, Sprite eyes, Sprite mouth)
        {
            _imgBody.sprite = body;
            _imgEyes.sprite = eyes;
            _imgMouth.sprite = mouth;
        }
    }
}