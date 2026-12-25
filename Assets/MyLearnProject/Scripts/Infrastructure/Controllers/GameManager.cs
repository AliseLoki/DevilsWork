using Assets.MyLearnProject.Scripts.Data;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.Infrastructure.Spawning;
using Assets.MyLearnProject.Scripts.PlayerScripts;
using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Controllers
{
    public class GameManager
    {
        private readonly PlayerData _playerData;
        private readonly Player _player;
        private readonly Spawner _spawner;
        private readonly GameUI _gameUI;
        private readonly SaveService _saveService;

        public GameManager(PlayerData playerData, Player player, Spawner spawner, GameUI gameUI, SaveService saveService)
        {
            _playerData = playerData;
            _player = player;
            _spawner = spawner;
            _gameUI = gameUI;
            _saveService = saveService;

            SubscribeToEvents();
        }

        public void Init(GameSession gameSession)
        {
            int startWave = 1;

            if (gameSession.SaveData != null)
            {
                _playerData.Heart = gameSession.SaveData.Hearts;
                _playerData.Score = gameSession.SaveData.Skulls;
                startWave = gameSession.SaveData.Wave;
            }
            else
            {
                _playerData.ResetHearts();
                _playerData.Score = 0;
            }

            StartGame(startWave, gameSession);
        }

        public void UnsubscribeFromEvents()
        {
            _playerData.HeartsFinished -= GameOver;

            _player.SkullIsPicked -= OnSkullIsPicked;
            _player.HeartIsPicked -= OnHeartIsPicked;

            _spawner.EnemyEscaped -= OnEnemyEscaped;
            _spawner.WaveStarted -= OnWaveStarted;
        }

        private void StartGame(int startWave, GameSession gameSession)
        {
            Time.timeScale = 1;

            _gameUI.StartGame(_playerData.Score, _playerData.Heart);
            _spawner.StartGame(startWave, gameSession.Difficulty);
        }

        private void SubscribeToEvents()
        {
            _playerData.HeartsFinished += GameOver;

            _player.SkullIsPicked += OnSkullIsPicked;
            _player.HeartIsPicked += OnHeartIsPicked;

            _spawner.EnemyEscaped += OnEnemyEscaped;
            _spawner.WaveStarted += OnWaveStarted;
        }

        private void OnWaveStarted(int wave)
        {
            SaveData newSaveData = new(_spawner.Difficulty, _playerData.Heart, _playerData.Score, wave);
            _saveService.Save(newSaveData);

            _gameUI.UpdateWaveTMP(wave);
        }

        private void OnEnemyEscaped()
        {
            _playerData.Heart--;
            _gameUI.UpdateHeartTMP(_playerData.Heart);
        }

        private void OnHeartIsPicked()
        {
            _playerData.Heart++;
            _gameUI.UpdateHeartTMP(_playerData.Heart);
        }

        private void OnSkullIsPicked()
        {
            _playerData.Score++;
            _gameUI.UpdateSkullsTMP(_playerData.Score);
        }

        private void GameOver()
        {
            _spawner.StopGame();
            _saveService.DeleteSave(_spawner.Difficulty);
            Time.timeScale = 0;
            _gameUI.ShowGameOverScreen();
        }
    }
}
