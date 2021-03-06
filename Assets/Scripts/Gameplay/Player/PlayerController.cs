using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private HealthSystem healthSystem = null;

    [SerializeField] private PlayerCollision collisionHandler = null;

    public HealthSystem HealthSystem
    {
        get
        {
            if (!healthSystem) healthSystem = GetComponent<HealthSystem>();

            return healthSystem;
        }
    }

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
    }

    private void OnEnable()
    {
        collisionHandler.OnBladeCollision += OnBladeCollision;
    }

    private void OnDisable()
    {
        collisionHandler.OnBladeCollision -= OnBladeCollision;
    }

    private void OnBladeCollision()
    {
        Debug.Log("blade");
    }
}
