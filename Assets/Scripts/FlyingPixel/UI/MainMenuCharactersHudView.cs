using System;
using System.Collections.Generic;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using Game.Utilities;
using FlyingPixel.Config;
using FlyingPixel.Enums;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

namespace FlyingPixel.UI
{
    public sealed class MainMenuCharactersHudView : BaseHud
    {
        public event Action OnRandomizeButtonClicked;

        public PlayerSkinImageView[] Templates;

        [SerializeField] private Button _btnRandomize;

        protected override void OnEnable()
        {
            _btnRandomize.onClick.AddListener(ButtonRandomizeClickHandler);
        }

        protected override void OnDisable()
        {
            _btnRandomize.onClick.RemoveListener(ButtonRandomizeClickHandler);
        }

        private void ButtonRandomizeClickHandler()
        {
            OnRandomizeButtonClicked.SafeInvoke();
        }
    }

    public sealed class MainMenuCharactersHudMediator : Mediator<MainMenuCharactersHudView>
    {
        [Inject] private FlyingPixelGameConfig _config;
        [Inject] private Managers.SkinManager _skinManager;

        protected override void Show()
        {
            _view.OnRandomizeButtonClicked += View_OnRandomizeButtonClicked;

            RandomizeSkins();
        }

        protected override void Hide()
        {
            _view.OnRandomizeButtonClicked -= View_OnRandomizeButtonClicked;
        }

        private void View_OnRandomizeButtonClicked()
        {
            RandomizeSkins();
        }

        private void RandomizeSkins()
        {
            var bodyCollection = new List<ConfigSkin>(_config.BodySkins);
            var eyesCollection = new List<ConfigSkin>(_config.EyesSkins);
            var mouthCollection = new List<ConfigSkin>(_config.MouthSkins);

            var random = new Random(DateTime.Now.Millisecond);

            bodyCollection.Shuffle(random);
            eyesCollection.Shuffle(random);
            mouthCollection.Shuffle(random);

            for (int i = 0, length = _view.Templates.Length; i < length; i++)
            {
                var skin = _view.Templates[i];
                var index = i % length;
                var body = _skinManager.GetSpriteById(SkinSectionType.Body, bodyCollection[index].Id);
                var eyes = _skinManager.GetSpriteById(SkinSectionType.Eyes, eyesCollection[index].Id);
                var mouth = _skinManager.GetSpriteById(SkinSectionType.Mouth, mouthCollection[index].Id);
                skin.UpdateSkin(body, eyes, mouth);
            }
        }
    }
}
