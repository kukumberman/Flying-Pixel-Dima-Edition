using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class InteractiveFaceInWorldView : BaseInteractiveFaceView
    {
        private Camera _camera;

        private Vector3 _mousePosition;
        private Vector2 _direction;

        private void Start()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            _mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);
            _direction = _mousePosition - _eyesCenter.position;
            _direction.Normalize();

            UpdateEyesPosition(_direction);
        }
    }
}
