using Assets.MyLearnProject.Scripts.PlayerScripts;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public abstract class PopUp : MonoBehaviour
    {
        //INHERITANCE
        [SerializeField] private AudioClip _pickUpSound;
        [SerializeField] private float _volume;

        public AudioClip PickUpSound => _pickUpSound;
        public float Volume => _volume;
        //TEMPLATE METHOD
        public void Use(Player player)
        {
            ApplyEffect(player);
            gameObject.SetActive(false);
        }
        //POLYMORPHISM
        protected abstract void ApplyEffect(Player player);
    }
}
