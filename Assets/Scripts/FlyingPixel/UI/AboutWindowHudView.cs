using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using FlyingPixel.Config;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class AboutWindowHudModel : Observable
    {
        public string ProjectUrl;
        public string ProjectUrlDisplay;
    }
    
    public sealed class AboutWindowHudView : BaseHudWithModel<AboutWindowHudModel>
    {
        public event Action OnCloseButtonClicked;

        [SerializeField] private Button _btnClose;
        [SerializeField] private Text _txtUrlPlaceholder;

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

        protected override void OnModelChanged(AboutWindowHudModel model)
        {
            _txtUrlPlaceholder.text = string.Format(_txtUrlPlaceholder.text, model.ProjectUrl, model.ProjectUrlDisplay);

            var preferredSize = _txtUrlPlaceholder.GetPreferredValues();
            
            var textTrasform = _txtUrlPlaceholder.transform as RectTransform;
            var sizeDelta = textTrasform.sizeDelta;
            sizeDelta.y = preferredSize.y;
            textTrasform.sizeDelta = sizeDelta;
        }
    }

    public sealed class AboutWindowHudMediator : Mediator<AboutWindowHudView>
    {
        [Inject] private HudManager _hudManager;
        [Inject] private FlyingPixelGameConfig _config;

        protected override void Show()
        {
            _view.OnCloseButtonClicked += View_OnCloseButtonClicked;

            _view.Model = new AboutWindowHudModel
            {
                ProjectUrl = _config.ProjectUrl,
                ProjectUrlDisplay = _config.ProjectUrlDisplay,
            };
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
