using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.Enums;
using FlyingPixel.Level;
using FlyingPixel.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FlyingPixel.States
{
    public sealed class GameplayState : GameState
    {
        [Inject] private HudManager _hudManager;
        [Inject] private LevelView _levelView;
        [Inject] private Managers.SkinManager _skinManager;

        public override void Initialize()
        {
            _levelView.PlayerView.gameObject.SetActive(true);

            UpdateSkin();

            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<GameplayHudMediator>();
        }

        private void UpdateSkin()
        {
            var skin = _levelView.PlayerView;

            var body = _skinManager.GetSelectedSprite(SkinSectionType.Body);
            var eyes = _skinManager.GetSelectedSprite(SkinSectionType.Eyes);
            var mouth = _skinManager.GetSelectedSprite(SkinSectionType.Mouth);

            skin.UpdateSkin(body, eyes, mouth);
        }
    }
}
