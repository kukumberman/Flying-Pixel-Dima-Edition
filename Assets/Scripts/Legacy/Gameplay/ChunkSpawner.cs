using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkSpawner : MonoBehaviour
{
    public class OnChunkSpawnedEventArgs
    {
        public Chunk Chunk = null;

        public OnChunkSpawnedEventArgs(Chunk chunk)
        {
            Chunk = chunk;
        }
    }

    public event System.Action<OnChunkSpawnedEventArgs> OnChunkSpawned;

    [SerializeField] private Chunk[] chunkPrefabs = null;
    [SerializeField] private int startAmount = 5;

    private int previousIndex = 0;

    private Vector3 nextSpawnPosition = Vector3.zero;

    public void SpawnBasicChunks(Vector3 startPosition)
    {
        nextSpawnPosition = startPosition;

        for (int i = 0; i < startAmount; i++)
        {
            SpawnChunk();
        }
    }

    public void SpawnChunkAt(Vector3 position)
    {
        nextSpawnPosition = position;

        SpawnChunk();
    }

    private void SpawnChunk()
    {
        int randomIndex = Random.Range(0, chunkPrefabs.Length);

        if (randomIndex == previousIndex)
        {
            randomIndex = (previousIndex + 1) % chunkPrefabs.Length;
        }

        previousIndex = randomIndex;

        Chunk chunk = Instantiate(chunkPrefabs[randomIndex], nextSpawnPosition, Quaternion.identity, transform);

        OnChunkSpawned?.Invoke(new OnChunkSpawnedEventArgs(chunk));

        nextSpawnPosition.x += chunk.HorizontalSize;
    }
}
