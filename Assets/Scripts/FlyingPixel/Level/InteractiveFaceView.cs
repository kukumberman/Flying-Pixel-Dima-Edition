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

            var inputMousePosition = Input.mousePosition;

            if (_canvas.renderMode == RenderMode.ScreenSpaceCamera && _canvas.worldCamera != null)
            {
                inputMousePosition = _canvas.worldCamera.ScreenToWorldPoint(inputMousePosition);
            }

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasTransform, inputMousePosition, null, out var mousePosition))
            {
                var direction = mousePosition - faceScreenPoint;
                direction.Normalize();

                UpdateEyesPosition(direction);
            }
        }
    }
}
