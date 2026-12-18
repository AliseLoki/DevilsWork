using Assets.MyLearnProject.Scripts.Data;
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

        private Pool _pool;
        private Fabrica _fabrica;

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
            _spawner.StartGame();
        }

        private void OnWaveStarted(int value)
        {
            _ui.UpdateWaveTMP(value);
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
            Time.timeScale = 0;
            _ui.ShowGameOverScreen();
        }
    }
}
