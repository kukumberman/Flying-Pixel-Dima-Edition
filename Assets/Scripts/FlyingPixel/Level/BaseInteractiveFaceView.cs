using UnityEngine;

namespace FlyingPixel.Level
{
    public class BaseInteractiveFaceView : MonoBehaviour
    {
        [SerializeField] protected float _radius;

        [SerializeField] protected bool _enableSmoothness;
        [SerializeField] protected float _smoothnessFactor = 1;

        [SerializeField] protected Transform _eyeLeft;
        [SerializeField] protected Transform _eyeRight;
        [SerializeField] protected Transform _eyesCenter;

        protected Vector2 _eyeLeftBasePosition;
        protected Vector2 _eyeRightBasePosition;

        protected virtual void Awake()
        {
            _eyeLeftBasePosition = _eyeLeft.localPosition;
            _eyeRightBasePosition = _eyeRight.localPosition;
        }

        protected void UpdateEyesPosition(Vector2 direction)
        {
            var targetLeft = _eyeLeftBasePosition + direction * _radius;
            var targetRight = _eyeRightBasePosition + direction * _radius;
            var smoothFactor = _smoothnessFactor * Time.deltaTime * 50;
            _eyeLeft.localPosition = !_enableSmoothness ? targetLeft : Vector3.Lerp(_eyeLeft.localPosition, targetLeft, smoothFactor);
            _eyeRight.localPosition = !_enableSmoothness ? targetRight : Vector3.Lerp(_eyeRight.localPosition, targetRight, smoothFactor);
        }
    }
}
