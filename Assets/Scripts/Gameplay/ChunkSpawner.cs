using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkSpawner : MonoBehaviour
{
    [SerializeField] private Chunk[] chunkPrefabs = null;
    [SerializeField] private int startAmount = 5;

    private int previousIndex = 0;

    private Vector3 nextSpawnPosition = Vector3.zero;

    private void Start()
    {
        for (int i = 0; i < startAmount; i++)
        {
            Spawn();
        }
    }

    private void Spawn()
    {
        int randomIndex = Random.Range(0, chunkPrefabs.Length);

        if (randomIndex == previousIndex)
        {
            randomIndex = (previousIndex + 1) % chunkPrefabs.Length;
        }

        previousIndex = randomIndex;

        Chunk chunk = Instantiate(chunkPrefabs[randomIndex], nextSpawnPosition, Quaternion.identity);

        nextSpawnPosition.x += chunk.HorizontalSize;
    }
}
