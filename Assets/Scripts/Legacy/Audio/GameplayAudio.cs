using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayAudio : MonoBehaviour
{
    [Header("Sounds")]
    [SerializeField] private AudioClip deathClip = null;
    [SerializeField] private AudioClip pickupClip = null;

    private AudioManager audioManager = null;
    private PlayerCollision playerCollision = null;

    private void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
        playerCollision = FindObjectOfType<PlayerCollision>();
    }

    private void OnEnable()
    {
        playerCollision.OnBladeCollision += OnBladeCollision;
        playerCollision.OnPickupCollision += OnPickupCollision;
    }

    private void OnDisable()
    {
        playerCollision.OnBladeCollision -= OnBladeCollision;
        playerCollision.OnPickupCollision -= OnPickupCollision;
    }

    private void OnBladeCollision()
    {
        audioManager.PlaySound(deathClip);
    }

    private void OnPickupCollision()
    {
        audioManager.PlaySound(pickupClip);
    }
}
