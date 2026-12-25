using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Audio
{
    public class AudioSystem : MonoBehaviour
    {
        [SerializeField] private AudioSource _effectsSource;
        [SerializeField] private AudioClip _hitAudio;

        public void PlayAttackEffect() => _effectsSource.PlayOneShot(_hitAudio);

        public void PlaySoundEffect(AudioClip pickUpSound, float volume) => _effectsSource.PlayOneShot(pickUpSound, volume);
    }
}
