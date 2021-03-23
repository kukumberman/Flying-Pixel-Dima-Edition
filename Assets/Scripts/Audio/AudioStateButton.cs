using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioStateButton : MonoBehaviour
{
    [SerializeField] private Button button = null;
    [SerializeField] private Image image = null;
    [Space]
    [SerializeField] private Sprite enabledSprite = null;
    [SerializeField] private Sprite disabledSprite = null;

    private AudioManager audioManager = null;

    private void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();

        button.onClick.AddListener(audioManager.ChangeState);
    }

    private void OnEnable()
    {
        audioManager.OnSoundSettingsChanged += OnSoundStateChanged;
    }

    private void OnDisable()
    {
        audioManager.OnSoundSettingsChanged -= OnSoundStateChanged;
    }

    private void OnSoundStateChanged(bool active)
    {
        image.sprite = active ? enabledSprite : disabledSprite;
    }
}
