using Core;
using Game.Core.UI;
using Game.UI.Hud;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class LobbyHudModel : Observable
    {
        public int Coins;
        public int Diamonds;
        public int MaxScore;

        public Sprite BodySprite;
        public Sprite EyesSprite;
        public Sprite MouthSprite;
    }

    public sealed class LobbyHudView : BaseHudWithModel<LobbyHudModel>
    {
        [SerializeField] private Image _imgBody;
        [SerializeField] private Image _imgEyes;
        [SerializeField] private Image _imgMouth;

        [SerializeField] private Text _txtScore;
        [SerializeField] private Text _txtCoins;
        [SerializeField] private Text _txtDiamonds;

        protected override void OnEnable()
        {

        }

        protected override void OnDisable()
        {

        }

        protected override void OnModelChanged(LobbyHudModel model)
        {
            _imgBody.sprite = model.BodySprite;
            _imgEyes.sprite = model.EyesSprite;
            _imgMouth.sprite = model.MouthSprite;

            _txtScore.text = $"{model.MaxScore}";
            _txtCoins.text = $"{model.Coins}";
            _txtDiamonds.text = $"{model.Diamonds}";
        }
    }

    public sealed class LobbyHudMediator : Mediator<LobbyHudView>
    {
        protected override void Show()
        {

        }

        protected override void Hide()
        {

        }
    }
}
