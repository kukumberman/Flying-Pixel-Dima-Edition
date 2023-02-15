using System.Collections.Generic;
using Injection;
using FlyingPixel.Level;
using UnityEngine;

namespace FlyingPixel.Managers
{
    public sealed class ChunkManager
    {
        [Inject] private LevelView _levelView;

        private ChunkSpawner _chunkSpawner;
        private CameraController _cameraController;

        private readonly List<Chunk> _spawnedChunks = new List<Chunk>();

        public void Initialize()
        {
            _chunkSpawner = _levelView.LegacyChunkSpawner;
            _cameraController = _levelView.LegacyCameraController;

            _chunkSpawner.OnChunkSpawned += ChunkSpawner_OnChunkSpawned;
        }

        public void Dispose()
        {
            _chunkSpawner.OnChunkSpawned -= ChunkSpawner_OnChunkSpawned;

            Clear();
        }

        public void Clear()
        {
            for (int i = _spawnedChunks.Count - 1; i >= 0; i--)
            {
                var chunk = _spawnedChunks[i];
                Object.Destroy(chunk.gameObject);
            }

            _spawnedChunks.Clear();
        }

        public void Spawn()
        {
            _chunkSpawner.SpawnBasicChunks(_cameraController.GetSidePosition(1));
        }

        public void TrySpawnNewChunk()
        {
            for (int i = 0, length = _spawnedChunks.Count; i < length; i++)
            {
                Chunk chunk = _spawnedChunks[i];

                Vector3 position = chunk.transform.position;

                if (position.x + chunk.HorizontalSize < _cameraController.GetSidePosition(-1).x)
                {
                    _spawnedChunks.Remove(chunk);
                    Object.Destroy(chunk.gameObject);
                    
                    Chunk lastChunk = _spawnedChunks[_spawnedChunks.Count - 1];
                    Vector3 newPosition = lastChunk.transform.position + Vector3.right * chunk.HorizontalSize;
                    _chunkSpawner.SpawnChunkAt(newPosition);

                    break;
                }
            }
        }

        public void TranslateChunks()
        {
            float moveSpeed = _levelView.ChunkMoveSpeed;

            for (int i = 0, length = _spawnedChunks.Count; i < length; i++)
            {
                var chunk = _spawnedChunks[i];

                chunk.transform.Translate(moveSpeed * Time.deltaTime * Vector3.left);
            }
        }

        public void UpdateChunks()
        {
            for (int i = 0, length = _spawnedChunks.Count; i < length; i++)
            {
                var chunk = _spawnedChunks[i];

                chunk.OnUpdate();
            }
        }

        private void ChunkSpawner_OnChunkSpawned(ChunkSpawner.OnChunkSpawnedEventArgs args)
        {
            _spawnedChunks.Add(args.Chunk);
        }
    }
}
