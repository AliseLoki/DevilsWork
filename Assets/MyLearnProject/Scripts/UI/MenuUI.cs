using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistance;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.Infrastructure;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField] private MenuAudio _audio;

        [SerializeField] private Button _easy;
        [SerializeField] private Button _medium;
        [SerializeField] private Button _new;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _hard;
        [SerializeField] private Button _leaderboard;
        [SerializeField] private GameObject _leaderboardPanel;
        [SerializeField] private GameObject _newLoadPanel;
        

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private CustomCursor _cursor;

        private SaveService _saveService;

        private GameSession _gameSession;
        private float _pauseBetweenScenes = 0.3f;
        private Difficulty _difficulty;

        private void Awake()
        {
            _easy.onClick.AddListener(() => SetDifficulty(Difficulty.Easy));
            _medium.onClick.AddListener(() => SetDifficulty(Difficulty.Medium));
            _hard.onClick.AddListener(() => SetDifficulty(Difficulty.Hard));
            _new.onClick.AddListener(StartNewGame);
            _continue.onClick.AddListener(ContinueSavedGame);
            _leaderboard.onClick.AddListener(ShowLeaderboard);
            _leaderboardPanel.SetActive(false);
            _newLoadPanel.SetActive(false);
        }

        public void Init(GameSession gameSession, SaveService saveService)
        {
            _gameSession = gameSession;
            _saveService = saveService;
        }

        private void ShowLeaderboard()
        {
            _leaderboardPanel.SetActive(true);
        }

        private void SetDifficulty(Difficulty difficulty)
        {
            _cursor.CanMove(false);
            _canvasGroup.interactable = false;
            _audio.StopSounds();
            _audio.PlayPressSound();
            

            if (_saveService.HasSave(difficulty))
            {
                _difficulty = difficulty;
                Invoke(nameof(ShowSaveLoadPanel), _pauseBetweenScenes);
            }
            else
            {
                _gameSession.StartNewGame(difficulty);
                Invoke(nameof(LoadGameScene), _pauseBetweenScenes);
            }
        }

        private void StartNewGame()
        {
            _saveService.DeleteSave(_difficulty);
            _gameSession.StartNewGame(_difficulty);
            LoadGameScene();
        }

        private void ContinueSavedGame()
        {
           SaveData data = _saveService.Load(_difficulty);
            _gameSession.ContinueGame(data);
            LoadGameScene();
        }

        private void ShowSaveLoadPanel()
        {
            _cursor.CanMove(true);
            _newLoadPanel.SetActive(true);      
        }

        private void LoadGameScene()
        {
            SceneManager.LoadScene(2);
        }
    }
}
