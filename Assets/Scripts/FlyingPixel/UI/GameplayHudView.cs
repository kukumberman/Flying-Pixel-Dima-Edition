using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.UI.Hud;
using Injection;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class GameplayHudModel : Observable
    {
        public int Score;
        public int Diamonds;
        public int Coins;
    }

    public sealed class GameplayHudView : BaseHudWithModel<GameplayHudModel>
    {
        public event Action OnPauseButtonClicked;

        [SerializeField] private Button _btnPause;

        [Space]
        [SerializeField] private Text _txtScore;
        [SerializeField] private Text _txtDiamonds;
        [SerializeField] private Text _txtCoins;
        
        protected override void OnEnable()
        {
            _btnPause.onClick.AddListener(ButtonPauseClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPause.onClick.RemoveListener(ButtonPauseClickHandler);
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            _txtScore.text = $"{model.Score}";
            _txtDiamonds.text = $"{model.Diamonds}";
            _txtCoins.text = $"{model.Coins}";
        }

        private void ButtonPauseClickHandler()
        {
            OnPauseButtonClicked.SafeInvoke();
        }
    }

    public sealed class GameplayHudMediator : Mediator<GameplayHudView>
    {
        [Inject] private HudManager _hudManager;
        [Inject] private PlayerController _playerController;

        private GameplayHudModel _model;

        protected override void Show()
        {
            _view.OnPauseButtonClicked += View_OnPauseButtonClicked;

            _playerController.OnCurrencyChanged += PlayerController_OnCurrencyChanged;
            _playerController.OnScoreChanged += PlayerController_OnScoreChanged;

            _model = new GameplayHudModel
            {
                Coins = 0,
                Diamonds = 0,
                Score = 0,
            };

            _view.Model = _model;
        }

        protected override void Hide()
        {
            _view.OnPauseButtonClicked -= View_OnPauseButtonClicked;

            _playerController.OnCurrencyChanged -= PlayerController_OnCurrencyChanged;
            _playerController.OnScoreChanged -= PlayerController_OnScoreChanged;
        }

        private void View_OnPauseButtonClicked()
        {
            _hudManager.ShowAdditional<PauseHudMediator>();
        }

        private void PlayerController_OnCurrencyChanged()
        {
            _model.Coins = _playerController.Coins;
            _model.Diamonds = _playerController.Diamonds;
            _model.SetChanged();
        }

        private void PlayerController_OnScoreChanged()
        {
            _model.Score = _playerController.Score;
            _model.SetChanged();
        }
    }
}
