using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.UI;
using FlyingPixel.Level;

namespace FlyingPixel.States
{
    public sealed class MainMenuState : GameState
    {
        [Inject] private HudManager _hudManager;
        [Inject] private LevelView _levelView;

        public override void Initialize()
        {
            _levelView.PlayerView.Display(false);
            _levelView.LegacyParallaxBackground.IsPlaying = true;

            _hudManager.ShowAdditional<MainMenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }
    }
}
