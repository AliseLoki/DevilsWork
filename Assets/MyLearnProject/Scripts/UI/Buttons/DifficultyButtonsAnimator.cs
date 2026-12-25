using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.MyLearnProject.Scripts.UI.Buttons
{
    public class DifficultyButtonsAnimator : ButtonAnimator
    {
        private static readonly int IdleOffsetHash = Animator.StringToHash("IdleOffset");

        [SerializeField] private MenuAudio _audio;
        [SerializeField, Range(0f, 1f)] private float _animationOffset;

        private void Awake()
        {
            _animator.SetFloat(IdleOffsetHash, _animationOffset);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            _audio.PlayBlowUpSound();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            _audio.StopSounds();
        }
    }
}
