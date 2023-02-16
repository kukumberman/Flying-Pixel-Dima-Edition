using Game.Domain;
using Game.States;
using Injection;
using FlyingPixel.Config;
using FlyingPixel.Enums;
using FlyingPixel.Managers;
using UnityEngine;
using Newtonsoft.Json;

namespace FlyingPixel.States
{
    public sealed class GameInitializeState : GameState
    {
        [Inject] private FlyingPixelStartBehaviour _game;
        [Inject] private GameStateManager _gameStateManager;
        [Inject] private Context _context;
        [Inject] private Managers.AudioManager _audioManager;

        private FlyingPixelGameConfig _config;
        private FlyingPixelGameModel _gameModel;

        public override void Initialize()
        {
            _config = JsonConvert.DeserializeObject<FlyingPixelGameConfig>(_game.Config.text);
            _gameModel = GameModel.Load<FlyingPixelGameModel>(_config);
            
            _context.Install(_config);
            _context.Install(_gameModel);
            _context.Install(new FlyingPixelSpriteManager());
            _context.Install(new Managers.SkinManager());
            _context.Install(new PauseManager());
            _context.ApplyInstall();

            _audioManager.ToggleVolume(_gameModel.AudioEnabled);

            _audioManager.PlayBackground();

            GameState next = GetNextState();
            _gameStateManager.SwitchToState(next);
        }

        public override void Dispose()
        {

        }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new MainMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.MainMenu:
                    return new MainMenuState();
                case StateType.Gameplay:
                    return new GameplayState();
                default:
                    Debug.LogWarning($"Initial swith for state [{_game.InitialState}] is not implemened");
                    return new MainMenuState();
            }
        }
    }
}
