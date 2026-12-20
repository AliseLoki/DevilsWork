using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class MenuAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _blowUpSound;
        [SerializeField] private AudioClip _pressSound;

        public void PlayBlowUpSound()
        {
            _audioSource.PlayOneShot(_blowUpSound);
        }

        public void StopSounds()
        {
            _audioSource.Stop();
        }

        public void PlayPressSound()
        {
            _audioSource.PlayOneShot(_pressSound);
        }
    }
}
