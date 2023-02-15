using UnityEngine;

namespace FlyingPixel.Level
{
    public sealed class LevelView : MonoBehaviour
    {
        [SerializeField]
        public PlayerView PlayerView;

        [SerializeField]
        public ChunkSpawner LegacyChunkSpawner;

        [SerializeField]
        public CameraController LegacyCameraController;

        [SerializeField]
        public float ChunkMoveSpeed = 1;

        [SerializeField]
        public BackgroundScroller LegacyParallaxBackground;
    }
}
