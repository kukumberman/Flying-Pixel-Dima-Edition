using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.UI;

namespace FlyingPixel.States
{
    public sealed class LobbyState : GameState
    {
        [Inject] private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<LobbyHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<LobbyHudMediator>();
        }
    }
}
