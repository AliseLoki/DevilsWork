using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class MenuAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _blowUpSound;
        [SerializeField] private AudioClip _pressSound;
        [SerializeField] private AudioClip _newLoadSound;

        public void PlayNewLoadSound()
        {
            _audioSource.PlayOneShot(_newLoadSound);
        }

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
