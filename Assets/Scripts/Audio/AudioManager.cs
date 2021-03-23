using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    private class SaveData
    {
        public bool IsEnabled = true;
    }

    public event System.Action<bool> OnSoundSettingsChanged;

    [Header("Clips")]
    [SerializeField] private AudioClip tapClip = null;
    [SerializeField] private AudioClip gameplayClip = null;

    [Header("Components")]
    [SerializeField] private AudioSource soundSource = null;
    [SerializeField] private AudioSource musicSource = null;

    private SaveData saveData = new SaveData();

    private SaveBehaviour saveBehaviour = null;

    private void Awake()
    {
        saveBehaviour = GetComponent<SaveBehaviour>();
    }

    private void Start()
    {
        if (saveBehaviour.Load(ref saveData))
        {
            Debug.Log("audio data loaded");
        }

        ForceEvent();

        UpdateVolume();

        musicSource.clip = gameplayClip;
        musicSource.Play();
    }

    public void PlayTap()
    {
        if (!saveData.IsEnabled) return;

        soundSource.PlayOneShot(tapClip);
    }

    public void PlaySound(AudioClip clip)
    {
        if (!saveData.IsEnabled) return;

        soundSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value01)
    {
        if (!saveData.IsEnabled) return;

        musicSource.volume = value01;
    }

    public void ChangeState()
    {
        saveData.IsEnabled = !saveData.IsEnabled;

        UpdateVolume();

        ForceEvent();

        Save();
    }

    private void UpdateVolume()
    {
        soundSource.volume = musicSource.volume = saveData.IsEnabled ? 1 : 0;
    }

    private void ForceEvent()
    {
        OnSoundSettingsChanged?.Invoke(saveData.IsEnabled);
    }

    private void Save()
    {
        saveBehaviour.Save(saveData);
    }
}
