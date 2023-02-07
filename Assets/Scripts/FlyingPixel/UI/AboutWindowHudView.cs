using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace FlyingPixel.UI
{
    public sealed class AboutWindowHudView : BaseHud
    {
        public event Action OnCloseButtonClicked;

        [SerializeField] private Button _btnClose;

        protected override void OnEnable()
        {
            _btnClose.onClick.AddListener(ButtonCloseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnClose.onClick.RemoveListener(ButtonCloseClickHandler);
        }

        private void ButtonCloseClickHandler()
        {
            OnCloseButtonClicked.SafeInvoke();
        }
    }

    public sealed class AboutWindowHudMediator : Mediator<AboutWindowHudView>
    {
        [Inject] private HudManager _hudManager;

        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;
        }

        protected override void Hide()
        {
            _view.OnCloseButtonClicked -= View_OnCloseButtonClicked;
        }

        private void View_OnCloseButtonClicked()
        {
            _hudManager.HideAdditional<AboutWindowHudMediator>();
        }
    }
}
