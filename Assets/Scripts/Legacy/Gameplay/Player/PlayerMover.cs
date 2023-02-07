using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private Transform shadow = null;
    [SerializeField] private Transform cube = null;

    [SerializeField] private bool isHardMode = false;
    [SerializeField] private float speed = 1;
    [SerializeField] private float height = 2;

    [Header("Rotating")]
    [SerializeField] private bool isRotating = false;
    [SerializeField] private int maxAngle = 20;
    [SerializeField] private float rotatingSpeedMultiplier = 1;

    private float elapsedTime = 0;

    private KeyCode[] keys = new KeyCode[] { KeyCode.Space, KeyCode.Mouse0 };

    public void OnUpdate()
    {
        elapsedTime += speed * Time.deltaTime;

        shadow.localPosition = Vector3.up * GetVerticalPosition();

        if (isRotating)
        {
            float angle = Mathf.Sin(elapsedTime * rotatingSpeedMultiplier) * maxAngle;
            cube.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        for (int i = 0; i < keys.Length; i++)
        {
            if (Input.GetKeyDown(keys[i]))
            {
                cube.localPosition = shadow.localPosition;

                break;
            }
        }
    }

    private float GetVerticalPosition()
    {
        float y = 0;

        if (isHardMode)
        {
            float noise = Mathf.PerlinNoise(elapsedTime, 0);
            noise = noise * 2 - 1;
            y = noise * height;
        }
        else
        {
            y = Mathf.Sin(elapsedTime) * height;
        }

        return y;
    }

    private void OnDrawGizmos()
    {
        Vector3 a = transform.position;

        Gizmos.color = Color.red;

        for (int i = -1; i <= 1; i++)
        {
            if (i == 0) continue;

            Vector3 point = Vector3.up * i * height;
            Gizmos.DrawLine(a, a + point);
        }
    }
}
