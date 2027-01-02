using Assets.MyLearnProject.Scripts.Data;
using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using Assets.MyLearnProject.Scripts.Infrastructure.Spawning;
using Assets.MyLearnProject.Scripts.PlayerScripts;
using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Controllers
{
    public class GameManager
    {
        private readonly PlayerData _playerData;
        private readonly Player _player;
        private readonly Spawner _spawner;
        private readonly GameUI _gameUI;
        private readonly SaveService _saveService;
        private readonly GameSession _gameSession;
        private readonly CoroutineRunner _coroutineRunner;

        public GameManager(PlayerData playerData, Player player, Spawner spawner, GameUI gameUI, SaveService saveService, GameSession gameSession, CoroutineRunner coroutineRunner)
        {
            _playerData = playerData;
            _player = player;
            _spawner = spawner;
            _gameUI = gameUI;
            _saveService = saveService;
            _gameSession = gameSession;
            _coroutineRunner = coroutineRunner;

            SubscribeToEvents();
        }

        public void Init()
        {
            int startWave = 1;

            if (_gameSession.SaveData != null)
            {
                _playerData.Heart = _gameSession.SaveData.Hearts;
                _playerData.Score = _gameSession.SaveData.Skulls;
                startWave = _gameSession.SaveData.Wave;
            }
            else
            {
                _playerData.ResetHearts();
                _playerData.Score = 0;
            }

            StartGame(startWave);
        }

        public void UnsubscribeFromEvents()
        {
            _playerData.HeartsFinished -= GameOver;

            _player.SkullIsPicked -= OnSkullIsPicked;
            _player.HeartIsPicked -= OnHeartIsPicked;

            _spawner.EnemyEscaped -= OnEnemyEscaped;
            _spawner.WaveStarted -= OnWaveStarted;

            _gameUI.RestartGame -= OnGameRestart;
        }

        private void StartGame(int startWave)
        {
            Time.timeScale = 1;

            _gameUI.StartGame(_playerData.Score, _playerData.Heart);
            _spawner.StartGame(startWave, _gameSession.Difficulty,_coroutineRunner);
        }

        private void SubscribeToEvents()
        {
            _playerData.HeartsFinished += GameOver;

            _player.SkullIsPicked += OnSkullIsPicked;
            _player.HeartIsPicked += OnHeartIsPicked;

            _spawner.EnemyEscaped += OnEnemyEscaped;
            _spawner.WaveStarted += OnWaveStarted;

            _gameUI.RestartGame += OnGameRestart;
        }

        private void OnGameRestart()
        {
            _gameSession.StartNewGame(_spawner.Difficulty);
            SceneManager.LoadScene((int)SceneID.MyGame);
        }

        private void OnWaveStarted(int wave)
        {
            SaveData newSaveData = new(_spawner.Difficulty, _playerData.Heart, _playerData.Score, wave);
            _saveService.Save(newSaveData);

            _gameUI.UpdateWave(wave);
        }

        private void OnEnemyEscaped()
        {
            _playerData.Heart--;
            _gameUI.UpdateHearts(_playerData.Heart);
        }

        private void OnHeartIsPicked()
        {
            _playerData.Heart++;
            _gameUI.UpdateHearts(_playerData.Heart);
        }

        private void OnSkullIsPicked()
        {
            _playerData.Score++;
            _gameUI.UpdateSkulls(_playerData.Score);
        }

        private void GameOver()
        {
            _spawner.StopGame();
            _saveService.DeleteSave(_spawner.Difficulty);
            Time.timeScale = 0;
            _gameUI.ShowGameOverScreen(true);
        }
    }
}
