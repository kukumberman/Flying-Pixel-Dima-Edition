using System;
using FlyingPixel.Enums;
using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class PlayerView : MonoBehaviour
    {
        public event Action<ObstacleView> OnCollision;

        [SerializeField] private SpriteRenderer _imgBody;
        [SerializeField] private SpriteRenderer _imgEyes;
        [SerializeField] private SpriteRenderer _imgMouth;
        [SerializeField] private SpriteRenderer _imgShadow;

        [Space]
        [SerializeField] private GameObject _headAnimation;
        [SerializeField] private Transform _body;
        [SerializeField] private WobbleRotator _wobbleRotator;

        [Space]
        [SerializeField] public float Amplitude;
        [SerializeField] public float Frequency;

        public Transform Shadow => _imgShadow.transform;
        public Transform Body => _body;

        public void Display(bool active)
        {
            Shadow.gameObject.SetActive(active);
            Body.gameObject.SetActive(active);
        }

        public void UseWobbleRotation(bool active)
        {
            _wobbleRotator.enabled = active;
        }

        public void UpdateSkin(Sprite body, Sprite eyes, Sprite mouth)
        {
            _imgBody.sprite = body;
            _imgEyes.sprite = eyes;
            _imgMouth.sprite = mouth;
            _imgShadow.sprite = body;
        }

        public void ShowHeadAnimation(bool active)
        {
            _headAnimation.SetActive(active);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<ObstacleView>(out var obstacle))
            {
                OnCollision.SafeInvoke(obstacle);
            }
        }

        private void OnDrawGizmos()
        {
            var pos = transform.position;
            pos.y = 0;

            var a = pos + Vector3.up * Amplitude;
            var b = pos - Vector3.up * Amplitude;
            
            Gizmos.color = Color.red;
            Gizmos.DrawLine(pos, a);
            Gizmos.DrawLine(pos, b);
            Gizmos.DrawWireSphere(a, 0.5f);
            Gizmos.DrawWireSphere(b, 0.5f);
        }
    }
}
