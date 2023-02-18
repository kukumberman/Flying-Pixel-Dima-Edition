using Game.Core;
using Game.Managers;
using Game.States;
using Injection;
using FlyingPixel.Enums;
using FlyingPixel.Level;
using FlyingPixel.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FlyingPixel.States
{
    public sealed class GameplayState : GameState
    {
        [Inject] private HudManager _hudManager;
        [Inject] private LevelView _levelView;
        [Inject] private Managers.SkinManager _skinManager;
        [Inject] private PauseManager _pauseManager;
        [Inject] private FlyingPixelGameModel _gameModel;
        [Inject] private Timer _timer;
        [Inject] private Context _context;
        [Inject] private Managers.AudioManager _audioManager;

        private PlayerController _playerController;
        private Managers.ChunkManager _chunkManager;

        public override void Initialize()
        {
            _levelView.LegacyParallaxBackground.IsPlaying = true;

            _chunkManager = new();

            var playerView = _levelView.PlayerView;
            playerView.Display(true);
            playerView.ShowHeadAnimation(false);
            playerView.UseWobbleRotation(true);

            _playerController = new PlayerController(playerView);
            _playerController.ResetPosition();

            _playerController.OnObstacleCollision += PlayerController_OnObstacleCollision;
            _playerController.OnAliveStateChanged += PlayerController_OnAliveStateChanged;
            _playerController.OnCurrencyChanged += PlayerController_OnCurrencyChanged;

            _context.Install(_playerController);
            _context.Install(_chunkManager);
            _context.ApplyInstall();

            UpdateSkin();

            _hudManager.ShowAdditional<GameplayHudMediator>();

            _timer.TICK += Timer_TICK;
            _timer.ONE_SECOND_TICK += Timer_ONE_SECOND_TICK;

            _chunkManager.Initialize();
            _chunkManager.Spawn();

            _pauseManager.OnPauseChanged += PauseManager_OnPauseChanged;
        }

        public override void Dispose()
        {
            _playerController.OnObstacleCollision -= PlayerController_OnObstacleCollision;
            _playerController.OnAliveStateChanged -= PlayerController_OnAliveStateChanged;
            _playerController.OnCurrencyChanged -= PlayerController_OnCurrencyChanged;

            _pauseManager.OnPauseChanged -= PauseManager_OnPauseChanged;

            _chunkManager.Dispose();
            _playerController.Dispose();

            _timer.TICK -= Timer_TICK;
            _timer.ONE_SECOND_TICK -= Timer_ONE_SECOND_TICK;

            _hudManager.HideAdditional<GameplayHudMediator>();
        }

        private void PauseManager_OnPauseChanged()
        {
            _levelView.LegacyParallaxBackground.IsPlaying = !_pauseManager.IsPaused;

            _playerController.View.UseWobbleRotation(!_pauseManager.IsPaused);
        }

        private void PlayerController_OnAliveStateChanged()
        {
            _playerController.View.UseWobbleRotation(!_playerController.IsDead);

            _playerController.View.ShowHeadAnimation(_playerController.IsDead);

            _levelView.LegacyParallaxBackground.IsPlaying = !_playerController.IsDead;
        }

        private void PlayerController_OnCurrencyChanged()
        {
            _audioManager.PlayCoinPickupSound();
        }

        private void UpdateSkin()
        {
            var skin = _levelView.PlayerView;

            var body = _skinManager.GetSelectedSprite(SkinSectionType.Body);
            var eyes = _skinManager.GetSelectedSprite(SkinSectionType.Eyes);
            var mouth = _skinManager.GetSelectedSprite(SkinSectionType.Mouth);

            skin.UpdateSkin(body, eyes, mouth);
        }

        private void PlayerController_OnObstacleCollision()
        {
            if (_playerController.IsDead)
            {
                return;
            }

            _audioManager.PlayFailureSound();

            _hudManager.ShowAdditional<GameplayFailureHudMediator>();
        }

        private void Timer_TICK()
        {
            if (_pauseManager.IsPaused)
            {
                return;
            }

            _chunkManager.UpdateChunks();

            if (_playerController.IsDead)
            {
                return;
            }

            _chunkManager.TranslateChunks();

            _playerController.DoUpdate();

            var inputAllowed = !EventSystem.current.IsPointerOverGameObject();

            if (KeyPressed() && inputAllowed)
            {
                _playerController.TeleportToShadow();
                _audioManager.PlayTeleportSound();
            }
        }

        private void Timer_ONE_SECOND_TICK()
        {
            if (_pauseManager.IsPaused)
            {
                return;
            }

            if (_playerController.IsDead)
            {
                return;
            }

            _playerController.Score += 1;

            _chunkManager.TrySpawnNewChunk();
        }

        private bool KeyPressed()
        {
            return Input.GetKeyDown(KeyCode.Mouse0);
        }
    }
}
