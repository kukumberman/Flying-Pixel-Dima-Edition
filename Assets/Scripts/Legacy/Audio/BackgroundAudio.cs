using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundAudio : MonoBehaviour
{
    private ImageFader imageFader = null;

    private AudioManager audioManager = null;

    private void Awake()
    {
        imageFader = FindObjectOfType<ImageFader>();

        audioManager = FindObjectOfType<AudioManager>();
    }

    private void OnEnable()
    {
        imageFader.OnGlobalFadeProgress += OnFadeProgress;
    }

    private void OnDisable()
    {
        imageFader.OnGlobalFadeProgress -= OnFadeProgress;
    }

    private void OnFadeProgress(float value01)
    {
        value01 = 1 - value01;
        audioManager.SetMusicVolume(value01);
    }
}
