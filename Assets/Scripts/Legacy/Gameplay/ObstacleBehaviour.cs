using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleBehaviour : MonoBehaviour
{
    [SerializeField] private BladeBehaviour blade = null;
    [SerializeField] private float moveSpeed = 2;
    [SerializeField] private bool isClosedPath = false;
    [SerializeField] private Transform[] points = null;

    private int pointIndex = 0;

    private Transform currentPoint = null;

    private bool isMovingForward = true;

    private void Start()
    {
        currentPoint = points[pointIndex];
        blade.transform.position = currentPoint.position;
    }

    public void OnUpdate()
    {
        blade.Rotate();
        blade.MoveTowards(currentPoint.position, moveSpeed);

        ValidateBladePosition();
    }

    private void ValidateBladePosition()
    {
        Vector3 pos = blade.transform.position;

        float distance = Vector3.Distance(pos, currentPoint.position);

        if (distance <= 0.5f)
        {
            if (isClosedPath)
            {
                if (++pointIndex == points.Length) pointIndex = 0;
            }
            else
            {
                int value = isMovingForward ? 1 : -1;
                pointIndex += value;
                pointIndex = Mathf.Clamp(pointIndex, 0, points.Length - 1);
                if (pointIndex == 0) isMovingForward = true;
                else if (pointIndex == points.Length - 1) isMovingForward = false;
            }

            currentPoint = points[pointIndex];
        }
    }

    private void OnDrawGizmos()
    {
        for (int i = 0; i < points.Length; i++)
        {
            if (!points[i]) continue;

            bool active = i == pointIndex;
            Gizmos.color = active ? Color.green : Color.red;
            Gizmos.DrawWireSphere(points[i].position, 0.5f);
        }

        Gizmos.color = Color.red;

        if (isClosedPath)
        {
            for (int i = 0; i < points.Length; i++)
            {
                int nextIndex = (i + 1) % points.Length;
                Gizmos.DrawLine(points[i].position, points[nextIndex].position);
            }
        }
        else
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                int nextIndex = i + 1;
                Gizmos.DrawLine(points[i].position, points[nextIndex].position);
            }
        }
    }
}
