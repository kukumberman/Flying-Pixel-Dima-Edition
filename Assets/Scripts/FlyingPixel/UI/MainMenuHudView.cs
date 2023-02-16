using System;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;
using FlyingPixel.Managers;
using FlyingPixel.States;
using UnityEngine;
using UnityEngine.UI;
using Game.Managers;
using Text = TMPro.TextMeshProUGUI;

namespace FlyingPixel.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        public Sprite AudioIconSprite;
        public int MaxScore;
    }
    
    public sealed class MainMenuHudView : BaseHudWithModel<MainMenuHudModel>
    {
        public event Action OnPlayButtonClicked;
        public event Action OnShopButtonClicked;
        public event Action OnAboutButtonClicked;
        public event Action OnAudioButtonClicked;

        [SerializeField] private Button _btnPlay;
        [SerializeField] private Button _btnShop;
        [SerializeField] private Button _btnAbout;
        [SerializeField] private Button _btnExit;
        [SerializeField] private Button _btnAudio;

        [Space]
        [SerializeField] private Image _imgAudio;

        [SerializeField] private Text _txtMaxScore;

        protected override void OnEnable()
        {
            _btnPlay.onClick.AddListener(ButtonPlayClickHandler);
            _btnShop.onClick.AddListener(ButtonShopClickHandler);
            _btnAbout.onClick.AddListener(ButtonAboutClickHandler);
            _btnExit.onClick.AddListener(ButtonExitClickHandler);
            _btnAudio.onClick.AddListener(ButtonAudioClickHandler);
        }

        protected override void OnDisable()
        {
            _btnPlay.onClick.RemoveListener(ButtonPlayClickHandler);
            _btnShop.onClick.RemoveListener(ButtonShopClickHandler);
            _btnAbout.onClick.RemoveListener(ButtonAboutClickHandler);
            _btnExit.onClick.RemoveListener(ButtonExitClickHandler);
            _btnAudio.onClick.RemoveListener(ButtonAudioClickHandler);
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            _imgAudio.sprite = model.AudioIconSprite;
            _txtMaxScore.text = $"{model.MaxScore}";
        }

        private void ButtonPlayClickHandler()
        {
            OnPlayButtonClicked.SafeInvoke();
        }

        private void ButtonShopClickHandler()
        {
            OnShopButtonClicked.SafeInvoke();
        }

        private void ButtonAboutClickHandler()
        {
            OnAboutButtonClicked.SafeInvoke();
        }

        private void ButtonExitClickHandler()
        {
            Application.Quit();
        }

        private void ButtonAudioClickHandler()
        {
            OnAudioButtonClicked.SafeInvoke();
        }
    }

    public sealed class MainMenuHudMediator : Mediator<MainMenuHudView>
    {
        [Inject] private FlyingPixelGameModel _gameModel;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private FlyingPixelSpriteManager _spriteManager;
        [Inject] private HudManager _hudManager;
        [Inject] private Managers.AudioManager _audioManager;

        private MainMenuHudModel _hudModel;

        protected override void Show()
        {
            _view.OnPlayButtonClicked += View_OnPlayButtonClicked;
            _view.OnShopButtonClicked += View_OnShopButtonClicked;
            _view.OnAboutButtonClicked += View_OnAboutButtonClicked;
            _view.OnAudioButtonClicked += View_OnAudioButtonClicked;

            _hudModel = new MainMenuHudModel();
            _hudModel.MaxScore = _gameModel.MaxScore;
            _hudModel.AudioIconSprite = _spriteManager.GetAudioIconSprite(_gameModel.AudioEnabled);

            _view.Model = _hudModel;
        }

        protected override void Hide()
        {
            _view.OnPlayButtonClicked -= View_OnPlayButtonClicked;
            _view.OnShopButtonClicked -= View_OnShopButtonClicked;
            _view.OnAboutButtonClicked -= View_OnAboutButtonClicked;
            _view.OnAudioButtonClicked -= View_OnAudioButtonClicked;
        }

        private void View_OnPlayButtonClicked()
        {
            _gameStateManager.SwitchToState(new GameplayState());
        }

        private void View_OnShopButtonClicked()
        {
            _hudManager.ShowAdditional<ShopWindowHudMediator>();
        }

        private void View_OnAboutButtonClicked()
        {
            _hudManager.ShowAdditional<AboutWindowHudMediator>();
        }

        private void View_OnAudioButtonClicked()
        {
            _gameModel.AudioEnabled = !_gameModel.AudioEnabled;
            _gameModel.Save();

            _audioManager.ToggleVolume(_gameModel.AudioEnabled);

            _hudModel.AudioIconSprite = _spriteManager.GetAudioIconSprite(_gameModel.AudioEnabled);
            _hudModel.SetChanged();
        }
    }
}
