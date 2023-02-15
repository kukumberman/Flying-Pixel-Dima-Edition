using FlyingPixel.Enums;
using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class ObstacleView : MonoBehaviour
    {
        [SerializeField] private CollisionType _collisionType;

        public CollisionType CollisionType => _collisionType;
    }
}
