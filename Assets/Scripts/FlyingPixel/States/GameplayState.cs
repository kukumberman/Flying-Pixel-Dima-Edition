using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FlyingPixel.States
{
    public sealed class GameplayState : GameState
    {
        [Inject] private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<GameplayHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<GameplayHudMediator>();
        }
    }
}
