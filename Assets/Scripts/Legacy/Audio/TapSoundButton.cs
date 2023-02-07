using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TapSoundButton : MonoBehaviour
{
    [SerializeField] private Button button = null;

    private AudioManager audioManager = null;

    private void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    private void Start()
    {
        button.onClick.AddListener(audioManager.PlayTap);
    }
}
