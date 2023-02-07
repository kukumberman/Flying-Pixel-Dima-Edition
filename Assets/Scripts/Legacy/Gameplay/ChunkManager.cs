using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2;

    private List<Chunk> spawnedChunks = new List<Chunk>();

    private CameraController cameraController = null;

    private ChunkSpawner chunkSpawner = null;

    private EndWindow endWindow = null;

    private PlayerCollision playerCollision = null;

    private bool isMoveAllowed = true;

    private void Awake()
    {
        cameraController = FindObjectOfType<CameraController>();

        chunkSpawner = FindObjectOfType<ChunkSpawner>();

        endWindow = FindObjectOfType<EndWindow>();

        playerCollision = FindObjectOfType<PlayerCollision>();
    }

    private void Start()
    {
        chunkSpawner.SpawnBasicChunks(cameraController.GetSidePosition(1));
    }

    private void OnEnable()
    {
        chunkSpawner.OnChunkSpawned += OnChunkSpawned;

        endWindow.OnGameContinued += OnGameContinued;

        playerCollision.OnBladeCollision += OnBladeCollision;
    }

    private void OnDisable()
    {
        chunkSpawner.OnChunkSpawned -= OnChunkSpawned;

        endWindow.OnGameContinued -= OnGameContinued;

        playerCollision.OnBladeCollision -= OnBladeCollision;
    }

    private void Update()
    {
        // dont move at all (but I think not the best way)
        //if (!isMoveAllowed) return;

        for (int i = 0, length = spawnedChunks.Count; i < length; i++)
        {
            Chunk chunk = spawnedChunks[i];

            Vector3 position = chunk.transform.position;

            if (position.x + chunk.HorizontalSize < cameraController.GetSidePosition(-1).x)
            {
                spawnedChunks.Remove(chunk);
                Destroy(chunk.gameObject);

                // dont spawn new chunk
                if (isMoveAllowed)
                {
                    Chunk lastChunk = spawnedChunks[spawnedChunks.Count - 1];
                    Vector3 newPosition = lastChunk.transform.position + Vector3.right * chunk.HorizontalSize;
                    chunkSpawner.SpawnChunkAt(newPosition);
                }

                break;
            }

            if (isMoveAllowed)
            {
                chunk.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
            }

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

    private void OnBladeCollision()
    {
        isMoveAllowed = false;
    }

    private void OnGameContinued()
    {
        // destoy all chunks

        for (int i = spawnedChunks.Count - 1; i >= 0; i--)
        {
            var chunk = spawnedChunks[i];

            spawnedChunks.RemoveAt(i);

            Destroy(chunk.gameObject);
        }

        // spawn new

        chunkSpawner.SpawnBasicChunks(cameraController.GetSidePosition(1));

        isMoveAllowed = true;
    }
}
