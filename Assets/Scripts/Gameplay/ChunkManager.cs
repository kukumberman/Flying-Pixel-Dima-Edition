using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2;

    private List<Chunk> spawnedChunks = new List<Chunk>();

    private Camera cam = null;
    private float cameraWidth = 0;

    private ChunkSpawner chunkSpawner = null;

    private void Awake()
    {
        cam = Camera.main;

        cameraWidth = cam.orthographicSize * 2 * cam.aspect;

        chunkSpawner = FindObjectOfType<ChunkSpawner>();
    }

    private void OnEnable()
    {
        chunkSpawner.OnChunkSpawned += OnChunkSpawned;
    }

    private void OnDisable()
    {
        chunkSpawner.OnChunkSpawned -= OnChunkSpawned;
    }

    private void Update()
    {
        for (int i = 0; i < spawnedChunks.Count; i++)
        {
            Chunk chunk = spawnedChunks[i];

            chunk.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }
    }

    private void OnChunkSpawned(ChunkSpawner.OnChunkSpawnedEventArgs args)
    {
        spawnedChunks.Add(args.Chunk);
    }
}
