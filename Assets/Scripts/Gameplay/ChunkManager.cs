using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2;

    private List<Chunk> spawnedChunks = new List<Chunk>();

    private CameraController cameraController = null;

    private ChunkSpawner chunkSpawner = null;

    private void Awake()
    {
        cameraController = FindObjectOfType<CameraController>();

        chunkSpawner = FindObjectOfType<ChunkSpawner>();
    }

    private void Start()
    {
        chunkSpawner.SpawnBasicChunks(cameraController.GetSidePosition(1));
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

            Vector3 position = chunk.transform.position;

            if (position.x + chunk.HorizontalSize < cameraController.GetSidePosition(-1).x)
            {
                spawnedChunks.Remove(chunk);
                Destroy(chunk.gameObject);


                Chunk lastChunk = spawnedChunks[spawnedChunks.Count - 1];
                Vector3 newPosition = lastChunk.transform.position + Vector3.right * chunk.HorizontalSize;
                chunkSpawner.SpawnChunkAt(newPosition);

                break;
            }

            chunk.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

            chunk.OnUpdate();
        }
    }

    private void OnDrawGizmos()
    {
        if (!cameraController) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(cameraController.GetSidePosition(-1), 1);
    }

    private void OnChunkSpawned(ChunkSpawner.OnChunkSpawnedEventArgs args)
    {
        spawnedChunks.Add(args.Chunk);
    }
}
