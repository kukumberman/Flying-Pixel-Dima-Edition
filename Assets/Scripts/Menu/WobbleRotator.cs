using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WobbleRotator : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 2;
    [SerializeField] private float baseAngle = 0;
    [SerializeField] private float maxAngle = 10;

    private float elapsedTime = 0;

    private void Update()
    {
        elapsedTime += rotateSpeed * Time.deltaTime;
        float angle = baseAngle + Mathf.Sin(elapsedTime) * maxAngle;

        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
