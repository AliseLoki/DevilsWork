using Assets.MyLearnProject.Scripts.Data.Enums;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _error;
        [SerializeField] private CanvasGroup _menuPanel;
        [SerializeField] private CanvasGroup _newLoad;
        [SerializeField] private CustomCursor _cursor;
        [SerializeField] private float _buttonResponseDelay = 0.3f;
        [Header("Buttons")]
        [SerializeField] private Button _easy;
        [SerializeField] private Button _medium;
        [SerializeField] private Button _hard;
        [SerializeField] private Button _new;
        [SerializeField] private Button _continue;

        public event Action<Difficulty> DifficultySelected;
        public event Action NewGameStarted;
        public event Action GameContinued;

        private void Awake()
        {
            _easy.onClick.AddListener(() => SetDifficulty(Difficulty.Easy, _easy));
            _medium.onClick.AddListener(() => SetDifficulty(Difficulty.Medium, _medium));
            _hard.onClick.AddListener(() => SetDifficulty(Difficulty.Hard, _hard));
            _new.onClick.AddListener(() => NewGameStarted?.Invoke());
            _continue.onClick.AddListener(() => GameContinued?.Invoke());

            _newLoad.gameObject.SetActive(false);
            _error.gameObject.SetActive(false);
        }

        public void ShowSaveLoadPanel() =>
            Invoke(nameof(ShowSaveLoadPanelImmediate), _buttonResponseDelay);

        public void ShowErrorMessage(string errorMessage)
        {
            _error.text = errorMessage;
            _error.gameObject.SetActive(true);
        }

        public void SetNewLoadInteractable(bool isInteractable) =>
            _newLoad.interactable = isInteractable;

        private void SetDifficulty(Difficulty difficulty, Button button)
        {
            button.gameObject.SetActive(false);
            _cursor.CanMove(false);
            _menuPanel.interactable = false;
            DifficultySelected?.Invoke(difficulty);
        }

        private void ShowSaveLoadPanelImmediate()
        {
            _cursor.CanMove(true);
            _newLoad.gameObject.SetActive(true);
        }
    }
}
