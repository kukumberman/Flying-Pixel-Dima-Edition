using UnityEngine;
using UnityEngine.Audio;

namespace FlyingPixel.Managers
{
    public sealed class AudioManager : MonoBehaviour
    {
        private const float kAudioMixerMutedValue = -80;
        private const float kAudioMixerDefaultValue = 0;

        private const string kAudioMasterVolumeName = "MasterVolume";

        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioSource _background;

        [Space]

        [SerializeField] private AudioClip _soundFailure;
        [SerializeField] private AudioClip _soundTeleport;
        [SerializeField] private AudioClip _soundClick;
        [SerializeField] private AudioClip _soundCoinPickup;

        public void PlayOneShot(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }
        
        public void PlayFailureSound()
        {
            PlayOneShot(_soundFailure);
        }

        public void PlayTeleportSound()
        {
            PlayOneShot(_soundTeleport);
        }

        public void PlayClickSound()
        {
            PlayOneShot(_soundClick);
        }

        public void PlayCoinPickupSound()
        {
            PlayOneShot(_soundCoinPickup);
        }

        public void PlayBackground()
        {
            _background.Play();
        }

        public void ToggleVolume(bool active)
        {
            var value = active ? kAudioMixerDefaultValue : kAudioMixerMutedValue;
            _audioMixer.SetFloat(kAudioMasterVolumeName, value);
        }
    }
}
