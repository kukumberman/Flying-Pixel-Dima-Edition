using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMover mover = null;
    [SerializeField] private PlayerCollision collisionHandler = null;

    private bool isMovingAllowed = true;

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
    }

    public void ContinuePlaying()
    {
        isMovingAllowed = true;
    }
}
