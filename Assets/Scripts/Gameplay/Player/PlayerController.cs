using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMover mover = null;
    [SerializeField] private PlayerCollision collisionHandler = null;
    [Space]
    [SerializeField] private GameObject statusKO = null;

    private bool isMovingAllowed = true;

    private void Start()
    {
        statusKO.SetActive(false);
    }

    private void OnEnable()
    {
        collisionHandler.OnBladeCollision += OnBladeCollision;
    }

    private void OnDisable()
    {
        collisionHandler.OnBladeCollision -= OnBladeCollision;
    }

    private void Update()
    {
        if (isMovingAllowed)
        {
            mover.OnUpdate();
        }
    }

    private void OnBladeCollision()
    {
        Debug.Log("player controller - blade");

        isMovingAllowed = false;

        statusKO.SetActive(true);
    }

    public void ContinuePlaying()
    {
        Vector3 pos = collisionHandler.transform.position;
        pos.y = 0;
        collisionHandler.transform.position = pos;

        isMovingAllowed = true;

        statusKO.SetActive(false);
    }
}
