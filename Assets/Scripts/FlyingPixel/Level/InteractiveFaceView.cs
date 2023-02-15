using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class InteractiveFaceView : BaseInteractiveFaceView
    {
        private Canvas _canvas;
        private RectTransform _canvasTransform;

        private void Start()
        {
            _canvas = GetComponentInParent<Canvas>();
            _canvasTransform = _canvas.transform as RectTransform;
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
    }
}
