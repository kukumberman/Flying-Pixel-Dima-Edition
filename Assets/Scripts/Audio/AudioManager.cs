using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip tapClip = null;
    [SerializeField] private AudioClip gameplayClip = null;

    [Header("Components")]
    [SerializeField] private AudioSource soundSource = null;
    [SerializeField] private AudioSource musicSource = null;

    private void Start()
    {
        musicSource.clip = gameplayClip;
        musicSource.Play();
    }

    public void PlayTap()
    {
        soundSource.PlayOneShot(tapClip);
    }

    public void PlaySound(AudioClip clip)
    {
        soundSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value01)
    {
        musicSource.volume = value01;
    }
}
