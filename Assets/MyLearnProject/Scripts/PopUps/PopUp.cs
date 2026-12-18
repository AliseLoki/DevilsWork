using Assets.MyLearnProject.Scripts.PlayerScripts;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public abstract class PopUp : MonoBehaviour
    {
        [SerializeField] private AudioClip _pickUpSound;
        [SerializeField] private float _volume;

        public AudioClip PickUpSound => _pickUpSound;
        public float Volume => _volume;

        public void Use(Player player)
        {
            ApplyEffect(player);
            gameObject.SetActive(false);
        }

        protected abstract void ApplyEffect(Player player);
    }
}
