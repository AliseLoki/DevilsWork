using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.MyLearnProject.Scripts.UI.Buttons
{
    public class ButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private static readonly int IsHighlightedHash = Animator.StringToHash("IsHighlighted");

        [SerializeField] protected Animator _animator;

        public virtual void OnPointerEnter(PointerEventData eventData) =>
            _animator.SetBool(IsHighlightedHash, true);

        public virtual void OnPointerExit(PointerEventData eventData) =>
            _animator.SetBool(IsHighlightedHash, false);
    }
}
