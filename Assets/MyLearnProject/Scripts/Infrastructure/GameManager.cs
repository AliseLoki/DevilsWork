using Assets.MyLearnProject.Scripts.Data;
using Assets.MyLearnProject.Scripts.DataPersistance;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.PlayerScripts;
using Assets.MyLearnProject.Scripts.UI;
using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private AudioSystem _audio;
        [SerializeField] private PrefabsCatalog _catalog;
        [SerializeField] private Spawner _spawner;
        [SerializeField] private Player _player;
        [SerializeField] private GameUI _ui;

        // чтобы настраивать в инспекторе временно здесь
        [SerializeField] private PlayerData _playerData = new();

        private int _startWave = 1;

        private Pool _pool;
        private Fabrica _fabrica;

        private SaveService _saveService;
       
        private void Awake()
        {
            _pool = new Pool();
            _fabrica = new Fabrica();

            Time.timeScale = 1;

            _playerData.ResetHearts();
        }

        private void OnEnable()
        {
            _playerData.HeartsFinished += GameOver;

            _player.SkullIsPicked += OnSkullIsPicked;
            _player.HeartIsPicked += OnHeartIsPicked;

            _spawner.EnemyEscaped += OnEnemyEscaped;
            _spawner.WaveStarted += OnWaveStarted;
        }

        private void OnDisable()
        {
            _playerData.HeartsFinished -= GameOver;

            _player.SkullIsPicked -= OnSkullIsPicked;
            _player.HeartIsPicked -= OnHeartIsPicked;

            _spawner.EnemyEscaped -= OnEnemyEscaped;
            _spawner.WaveStarted -= OnWaveStarted;
        }

        private void Start()
        {
            _ui.StartGame(_playerData.Score, _playerData.Heart);

            _spawner.Init(_pool, _fabrica, _catalog, _audio);
            _spawner.StartGame(_startWave);
        }

        public void Init(GameSession gameSession, SaveService saveService)
        {
            _spawner.Difficulty = gameSession.Difficulty;
            _saveService = saveService;

            if (gameSession.SaveData!=null)
            {
                _playerData.Heart = gameSession.SaveData.Hearts;
                _playerData.Score = gameSession.SaveData.Skulls;
                _startWave = gameSession.SaveData.Wave;
            }
        }

        private void OnWaveStarted(int wave)
        {
            SaveData newSaveData = new(_spawner.Difficulty,_playerData.Heart,_playerData.Score,wave);
            _saveService.Save(newSaveData);

            _ui.UpdateWaveTMP(wave);
        }

        private void OnEnemyEscaped()
        {
            _playerData.Heart--;
            _ui.UpdateHeartTMP(_playerData.Heart);
        }

        private void OnHeartIsPicked()
        {
            _playerData.Heart++;
            _ui.UpdateHeartTMP(_playerData.Heart);
        }

        private void OnSkullIsPicked()
        {
            _playerData.Score++;
            _ui.UpdateSkullsTMP(_playerData.Score);
        }

        private void GameOver()
        {
            _spawner.StopGame();
            _saveService.DeleteSave(_spawner.Difficulty);
            Time.timeScale = 0;
            _ui.ShowGameOverScreen();
        }
    }
}
