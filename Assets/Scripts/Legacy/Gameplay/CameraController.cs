using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private float cameraWidth = 0;

    private Camera cam = null;

    private bool isCalculated = false;

    private void Awake()
    {
        cam = Camera.main;

        Calculate();
    }

    private void Calculate()
    {
        float height = FindObjectOfType<BackgroundLayer>().GetComponent<SpriteRenderer>().bounds.extents.y;

        cam.orthographicSize = height;

        // recalculate width after setting new ortorgraphic size
        cameraWidth = GetCameraWidth();

        isCalculated = true;
    }

    private float GetCameraWidth()
    {
        return cam.orthographicSize * 2 * cam.aspect;
    }

    // -1: returns left side, 1: returns right side
    public Vector3 GetSidePosition(int x, float z = 0)
    {
        if (!isCalculated)
        {
            Debug.Log("camera calculated at outside self");
            Calculate();
        }

        var selfPosition = transform.position;
        selfPosition.z = z;

        return selfPosition + Vector3.right * cameraWidth * 0.5f * x;
    }
}
