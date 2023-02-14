using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class InteractiveFaceView : MonoBehaviour
    {
        [SerializeField] private int _radius;

        [SerializeField] private bool _enableSmoothness;
        [SerializeField] private float _smoothnessFactor = 1;

        [SerializeField] private Transform _eyeLeft;
        [SerializeField] private Transform _eyeRight;
        [SerializeField] private Transform _eyesCenter;

        private Vector2 _eyeLeftBasePosition;
        private Vector2 _eyeRightBasePosition;

        private Canvas _canvas;
        private RectTransform _canvasTransform;

        private void Start()
        {
            _canvas = GetComponentInParent<Canvas>();
            _canvasTransform = _canvas.transform as RectTransform;

            _eyeLeftBasePosition = _eyeLeft.localPosition;
            _eyeRightBasePosition = _eyeRight.localPosition;
        }

        private void Update()
        {
            var matrix = _canvasTransform.worldToLocalMatrix;
            Vector2 faceScreenPoint = matrix.MultiplyPoint(_eyesCenter.position);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasTransform, Input.mousePosition, null, out var mousePosition))
            {
                var direction = mousePosition - faceScreenPoint;
                direction.Normalize();

                UpdateEyesPosition(direction);
            }
        }

        private void UpdateEyesPosition(Vector2 direction)
        {
            var targetLeft = _eyeLeftBasePosition + direction * _radius;
            var targetRight = _eyeRightBasePosition + direction * _radius;
            var smoothFactor = _smoothnessFactor * Time.deltaTime * 50;
            _eyeLeft.localPosition = !_enableSmoothness ? targetLeft : Vector3.Lerp(_eyeLeft.localPosition, targetLeft, smoothFactor);
            _eyeRight.localPosition = !_enableSmoothness ? targetRight : Vector3.Lerp(_eyeRight.localPosition, targetRight, smoothFactor);
        }
    }
}
