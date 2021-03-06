using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] private Vector2 size = Vector2.zero;

    public float HorizontalSize => size.x;

    private ObstacleBehaviour[] obstacles = new ObstacleBehaviour[0];

    private void Start()
    {
        obstacles = GetComponentsInChildren<ObstacleBehaviour>();
    }

    private void Update()
    {
        for (int i = 0; i < obstacles.Length; i++)
        {
            obstacles[i].MoveBlade();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 center = transform.position + new Vector3(size.x / 2, 0);
        Gizmos.DrawWireCube(center, size);
    }
}
