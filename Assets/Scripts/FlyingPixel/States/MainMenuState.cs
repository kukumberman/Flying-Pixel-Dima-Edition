using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.UI;

namespace FlyingPixel.States
{
    public sealed class MainMenuState : GameState
    {
        [Inject] private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MainMenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }
    }
}
