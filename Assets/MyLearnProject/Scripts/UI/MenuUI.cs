using Assets.MyLearnProject.Scripts.Infrastructure;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField] private MenuAudio _audio;

        [SerializeField] private Button _easy;
        [SerializeField] private Button _medium;
        [SerializeField] private Button _hard;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private CustomCursor _cursor;

        private int _minDifficulty = 1;
        private int _medDifficulty = 2;
        private int _maxDifficulty = 3;

        private void Awake()
        {
            _easy.onClick.AddListener(() => SetDifficulty(_minDifficulty));
            _medium.onClick.AddListener(() => SetDifficulty(_medDifficulty));
            _hard.onClick.AddListener(() => SetDifficulty(_maxDifficulty));
        }

        public void Init(GameSession gameSession)
        {

        }

        private void SetDifficulty(int value)
        {
            _cursor.StopMoving();
            _canvasGroup.interactable = false;
            _audio.StopSounds();
            _audio.PlayPressSound();
        }
    }
}
