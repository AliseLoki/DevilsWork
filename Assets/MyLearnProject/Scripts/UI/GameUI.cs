using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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

        public void StartGame(int skulls, int hearts)
        {
            _gameOverText.gameObject.SetActive(false);
            _restartButton.gameObject.SetActive(false);
            UpdateHeartTMP(hearts);
            UpdateSkullsTMP(skulls);
        }

        public void UpdateSkullsTMP(int value)
        {
            _skullTMP.text = SkullsText + value;
        }

        public void UpdateHeartTMP(int value)
        {
            _heartTMP.text = HeartsText + value;
        }

        public void ShowGameOverScreen()
        {
            _gameOverText.gameObject.SetActive(true);
            _restartButton.gameObject.SetActive(true);
        }

        public void RestartGame()
        {
            //change later
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void UpdateWaveTMP(int value)
        {
            _waveTMP.text = WaveText + value;
        }
    }
}
