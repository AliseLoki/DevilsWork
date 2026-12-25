using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class GameUI : MonoBehaviour
    {
        private const string SkullsText = "Skulls: ";
        private const string HeartsText = "Hearts: ";
        private const string WaveText = "Wave: ";

        [SerializeField] private TMP_Text _skullTMP;
        [SerializeField] private TMP_Text _heartTMP;
        [SerializeField] private TMP_Text _waveTMP;
        [SerializeField] private TMP_Text _gameOverText;
        [SerializeField] private Button _restartButton;

        public event Action RestartGame;

        public void StartGame(int skulls, int hearts)
        {
            _restartButton.onClick.AddListener(() => RestartGame?.Invoke());

            ShowGameOverScreen(false);
            UpdateHearts(hearts);
            UpdateSkulls(skulls);
        }

        public void UpdateSkulls(int value) => _skullTMP.text = SkullsText + value;

        public void UpdateHearts(int value) => _heartTMP.text = HeartsText + value;

        public void UpdateWave(int value) => _waveTMP.text = WaveText + value;

        public void ShowGameOverScreen(bool isActive)
        {
            _gameOverText.gameObject.SetActive(isActive);
            _restartButton.gameObject.SetActive(isActive);
        }
    }
}
