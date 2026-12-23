using Assets.MyLearnProject.Scripts.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class AnimateLeaderboardButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly int IsHighLigtedHash = Animator.StringToHash("IsHighlited");
        [SerializeField] private Animator _animator;
       // [SerializeField] private MenuAudio _audio;

        public void OnPointerEnter(PointerEventData eventData)
        {
            _animator.SetBool(IsHighLigtedHash, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _animator.SetBool(IsHighLigtedHash, false);
        }
    }
}
