using Injection;
using FlyingPixel.Config;
using FlyingPixel.Level;
using FlyingPixel.Enums;
using UnityEngine;
using System;

namespace FlyingPixel
{
    public sealed class PlayerController
    {
        public event Action OnCurrencyChanged;
        public event Action OnScoreChanged;
        public event Action OnObstacleCollision;
        public event Action OnAliveStateChanged;

        [Inject] private FlyingPixelGameConfig _config;

        public readonly PlayerView View;

        private float _elapsedTime;
        private bool _isDead;
        private int _deathCounter;
        private int _score;

        public int Coins;
        public int Diamonds;

        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                OnScoreChanged.SafeInvoke();
            }
        }

        public bool IsDead
        {
            get => _isDead;
            set
            {
                if (_isDead != value)
                {
                    _isDead = value;

                    OnAliveStateChanged.SafeInvoke();
                }
            }
        }

        public PlayerController(PlayerView view)
        {
            View = view;

            View.OnCollision += View_OnCollision;
        }

        public void Dispose()
        {
            View.OnCollision -= View_OnCollision;
        }

        private void View_OnCollision(ObstacleView obstacle)
        {
            switch (obstacle.CollisionType)
            {
                case CollisionType.Obstacle:
                    _deathCounter++;
                    OnObstacleCollision.SafeInvoke();
                    IsDead = true;
                    break;
                case CollisionType.Coin:
                    Coins += _config.PickupCoinsAmount;
                    OnCurrencyChanged.SafeInvoke();
                    obstacle.gameObject.SetActive(false);
                    break;
                case CollisionType.Diamond:
                    Diamonds += _config.PickupDiamondsAmount;
                    OnCurrencyChanged.SafeInvoke();
                    obstacle.gameObject.SetActive(false);
                    break;
                default:
                    break;
            }
        }

        public void DoUpdate()
        {
            _elapsedTime += Time.deltaTime;

            float height = Mathf.Sin(_elapsedTime * View.Frequency) * View.Amplitude;

            var pos = View.Body.localPosition;
            pos.y = height;
            View.Shadow.localPosition = pos;
        }

        public void TeleportToShadow()
        {
            View.Body.position = View.Shadow.position;
        }

        public int GetPrice()
        {
            return (int)Math.Pow(2, _deathCounter - 1);
        }

        public void ResetPosition()
        {
            _elapsedTime = 0;
            View.Body.localPosition = Vector3.zero;
        }
    }
}
