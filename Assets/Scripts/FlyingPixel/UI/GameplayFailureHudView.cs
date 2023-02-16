using System;
using Core;
using Game.Core.UI;
using Game.Managers;
using Game.States;
using Game.UI.Hud;
using Injection;
using FlyingPixel.States;
using UnityEngine;
using UnityEngine.UI;
using Text = TMPro.TextMeshProUGUI;
using System.Collections;

namespace FlyingPixel.UI
{
    public sealed class GameplayFailureHudModel : Observable
    {
        public bool ShowContinueOffer;

        public int Diamonds;
        public int Price;
    }

    public sealed class GameplayFailureHudView : BaseHudWithModel<GameplayFailureHudModel>
    {
        public event Action OnContinueButtonClicked;
        public event Action OnTimeElapsed;
        public event Action OnRestartButtonClicked;
        public event Action OnMenuButtonClicked;

        [SerializeField] private int _displayDurationInSeconds;

        [Space]
        [SerializeField] private GameObject _containerWithTimer;
        [SerializeField] private GameObject _containerDefault;

        [Space]
        [SerializeField] private Button _btnRestart;
        [SerializeField] private Button _btnMenu;

        [Space]
        [SerializeField] private Text _txtDiamonds;
        [SerializeField] private Text _txtPrice;
        [SerializeField] private Button _btnContinue;
        [SerializeField] private Image _imgProgress;

        private float _elapsedTime;

        private Coroutine _timeOfferCoroutine;

        private IEnumerator TimeOfferCoroutine()
        {
            yield return new WaitForSeconds(_displayDurationInSeconds);

            OnTimeElapsed.SafeInvoke();
        }

        protected override void OnEnable()
        {
            _btnContinue.onClick.AddListener(ButtonContinueClickHandler);
            _btnRestart.onClick.AddListener(ButtonRestartClickHandler);
            _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
        }

        protected override void OnDisable()
        {
            if (_timeOfferCoroutine != null)
            {
                StopCoroutine(_timeOfferCoroutine);
            }
            
            _btnContinue.onClick.RemoveListener(ButtonContinueClickHandler);
            _btnRestart.onClick.RemoveListener(ButtonRestartClickHandler);
            _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
        }

        protected override void OnModelChanged(GameplayFailureHudModel model)
        {
            if (Model.ShowContinueOffer)
            {
                _timeOfferCoroutine = StartCoroutine(TimeOfferCoroutine());
            }

            _containerWithTimer.SetActive(model.ShowContinueOffer);
            _containerDefault.SetActive(!model.ShowContinueOffer);

            _txtDiamonds.text = $"{model.Diamonds}";
            _txtPrice.text = $"{model.Price}";
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            _imgProgress.fillAmount = 1 - _elapsedTime / _displayDurationInSeconds;
        }

        private void ButtonContinueClickHandler()
        {
            OnContinueButtonClicked.SafeInvoke();
        }

        private void ButtonRestartClickHandler()
        {
            OnRestartButtonClicked.SafeInvoke();
        }

        private void ButtonMenuClickHandler()
        {
            OnMenuButtonClicked.SafeInvoke();
        }
    }

    public sealed class GameplayFailureHudMediator : Mediator<GameplayFailureHudView>
    {
        [Inject] private PlayerController _playerController;
        [Inject] private FlyingPixelGameModel _gameModel;
        [Inject] private HudManager _hudManager;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private Managers.ChunkManager _chunkManager;

        private GameplayFailureHudModel _model;
        
        protected override void Show()
        {
            _view.OnContinueButtonClicked += View_OnContinueButtonClicked;
            _view.OnTimeElapsed += View_OnTimeElapsed;
            _view.OnRestartButtonClicked += View_OnRestartButtonClicked;
            _view.OnMenuButtonClicked += View_OnMenuButtonClicked;

            _model = new GameplayFailureHudModel
            {
                ShowContinueOffer = _gameModel.Diamonds >= _playerController.GetPrice(),
                Diamonds = _gameModel.Diamonds,
                Price = _playerController.GetPrice(),
            };

            _view.Model = _model;
        }

        protected override void Hide()
        {
            _view.OnContinueButtonClicked -= View_OnContinueButtonClicked;
            _view.OnTimeElapsed -= View_OnTimeElapsed;
            _view.OnRestartButtonClicked -= View_OnRestartButtonClicked;
            _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
        }

        private void View_OnContinueButtonClicked()
        {
            ContinueGameplay();
        }

        private void View_OnTimeElapsed()
        {
            _model.ShowContinueOffer = false;
            _model.SetChanged();
        }

        private void View_OnRestartButtonClicked()
        {
            RestartGameplay();
        }

        private void View_OnMenuButtonClicked()
        {
            BackToMainMenu();
        }

        private void HideSelf()
        {
            _hudManager.HideAdditional<GameplayFailureHudMediator>();
        }

        private void ContinueGameplay()
        {
            _gameModel.Diamonds -= _model.Price;
            _gameModel.Save();

            _chunkManager.Clear();
            _chunkManager.Spawn();

            _playerController.ResetPosition();
            _playerController.IsDead = false;

            HideSelf();
        }

        private void RestartGameplay()
        {
            HideSelf();

            SavePlayerProgress();

            _gameStateManager.SwitchToState<GameplayState>();
        }

        private void BackToMainMenu()
        {
            HideSelf();

            SavePlayerProgress();

            _gameStateManager.SwitchToState<MainMenuState>();
        }

        private void SavePlayerProgress()
        {
            _gameModel.Diamonds += _playerController.Diamonds;
            _gameModel.Coins += _playerController.Coins;
            
            if (_playerController.Score > _gameModel.MaxScore)
            {
                _gameModel.MaxScore = _playerController.Score;
            }

            _gameModel.Save();
        }
    }
}
