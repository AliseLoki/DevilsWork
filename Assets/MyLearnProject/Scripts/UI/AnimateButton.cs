using Assets.MyLearnProject.Scripts.Infrastructure;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class AnimateButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly int IsHighlitedHash = Animator.StringToHash("IsHighlited");
        private static readonly int IdleOffsetHash = Animator.StringToHash("IdleOffset");
        [SerializeField] private Animator _animator;
        [SerializeField] private MenuAudio _audio;
        [SerializeField,Range(0f, 1f)] private float _animationOffset;

        private void Awake()
        {
            _animator.SetFloat(IdleOffsetHash,_animationOffset);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _animator.SetBool(IsHighlitedHash, true);
            _audio.PlayBlowUpSound();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _animator.SetBool(IsHighlitedHash, false);
            _audio.StopSounds();
        }
    }
}
