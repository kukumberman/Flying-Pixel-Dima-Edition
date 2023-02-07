using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BladeBehaviour : MonoBehaviour
{
    [SerializeField] private Transform sprite = null;
    [SerializeField] private float rotateSpeed = 20;

    private float angle = 0;

    private void Update()
    {
        angle += rotateSpeed * Time.deltaTime;

        sprite.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void MoveTowards(Vector3 position, float speed)
    {
        transform.position = Vector3.MoveTowards(transform.position, position, speed * Time.deltaTime);
    }
}
