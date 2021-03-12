using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip tapClip = null;

    [Header("Components")]
    [SerializeField] private AudioSource soundSource = null;

    public void PlayTap()
    {
        soundSource.PlayOneShot(tapClip);
    }
}
