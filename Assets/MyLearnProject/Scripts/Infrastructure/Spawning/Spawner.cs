using Assets.MyLearnProject.Scripts.Data;
using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.Enemies;
using Assets.MyLearnProject.Scripts.Environment;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using Assets.MyLearnProject.Scripts.PopUps;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Spawning
{
    public class Spawner : MonoBehaviour
    {
        [Header("ObjectsInScene")]
        [SerializeField] private List<Gate> _gates;
        [SerializeField] private List<Transform> _cauldrons;
        [SerializeField] private Transform _bonusPlatform;
      
        private Factory _factory;
        private Pool _pool;
        private PrefabsCatalog _catalog;
        private AudioSystem _audio;

        private int _wave = 0;
        private bool _isGameOver = false;

        private Difficulty _difficulty;

        public Difficulty Difficulty => _difficulty;

        public event Action EnemyEscaped;
        public event Action<int> WaveStarted;

        private void OnDestroy()
        {
            UnsubscribeFromEnemiesEvents();
        }

        public void Init(Pool pool, Factory factory, PrefabsCatalog catalog, AudioSystem audio)
        {
            _pool = pool;
            _factory = factory;
            _catalog = catalog;
            _audio = audio;
        }

        public void StartGame(int startWave, Difficulty difficulty, CoroutineRunner coroutineRunner)
        {
            _difficulty = difficulty;
            _wave = startWave - 1;
            InitializePool(coroutineRunner);
            SetDifficultyForAllEnemies();
            SubscribeToEnemiesEvents();
            ActivateEnemies(_gates);
        }

        public void StopGame() => _isGameOver = true;

        private void SetDifficultyForAllEnemies()
        {
            foreach (var enemy in _pool.Enemies)
            {
                enemy.SetDifficulty(Difficulty);
            }
        }

        private void ActivateEnemies(List<Gate> gates)
        {
            if (_isGameOver) return;

            _wave++;
            WaveStarted?.Invoke(_wave);
            ActivatePopUp();

            foreach (Enemy enemy in _pool.Enemies)
            {
                Transform randomGate = gates[UnityEngine.Random.Range(0, gates.Count)].transform;
                enemy.InitGates(randomGate);
                enemy.UpdatePosition();
                enemy.IncreaseSpeed(_wave);
                enemy.StartEnemyBehaviour();
                enemy.gameObject.SetActive(true);
            }
        }

        private void SubscribeToEnemiesEvents()
        {
            foreach (Enemy enemy in _pool.Enemies)
            {
                enemy.EnemyKilled += OnEnemyKilled;
                enemy.EnemyEscaped += OnEnemyEscaped;
            }
        }

        private void UnsubscribeFromEnemiesEvents()
        {
            if (_pool == null) return;

            foreach (Enemy enemy in _pool.Enemies)
            {
                enemy.EnemyKilled -= OnEnemyKilled;
                enemy.EnemyEscaped -= OnEnemyEscaped;
            }
        }

        private void OnEnemyKilled(Enemy enemy)
        {
            if (_isGameOver) return;

            SpawnSkull(enemy);

            if (!_pool.HasActiveEnemies()) ActivateEnemies(_gates);
        }

        private void SpawnSkull(Enemy enemy)
        {
            Skull newSkull = _pool.GetInactiveSkull();

            if (newSkull == null)
            {
                newSkull = _factory.CreateNewSkull(_catalog.Skull);
                _pool.AddSkull(newSkull);
            }

            newSkull.transform.position = enemy.transform.position;
            newSkull.gameObject.SetActive(true);
        }

        private void OnEnemyEscaped()
        {
            if (_isGameOver) return;

            EnemyEscaped?.Invoke();
            if (!_pool.HasActiveEnemies()) ActivateEnemies(_gates);
        }

        private void ActivatePopUp()
        {
            if (_bonusPlatform.childCount <= _pool.CountActivePopUps()) return;

            var newPopUp = _pool.GetInactivePopUp();

            if (newPopUp == null) return;

            var spawnPos = ChooseSpawnPose();

            if (spawnPos == null) return;

            newPopUp.transform.position = spawnPos.position;
            newPopUp.gameObject.SetActive(true);
        }

        private Transform ChooseSpawnPose()
        {
            foreach (Transform child in _bonusPlatform.transform)
            {
                bool isOccupied = false;

                foreach (var popUp in _pool.PopUps)
                {
                    if (popUp.gameObject.activeSelf && popUp.transform.position == child.position)
                    {
                        isOccupied = true;
                        break;
                    }
                }

                if (!isOccupied) return child;
            }

            return null;
        }

        private void InitializePool(CoroutineRunner coroutineRunner)
        {
            _pool.AddEnemies(_factory.CreateEnemies(_audio, _cauldrons, _catalog.Enemy,coroutineRunner));
            _pool.AddSkulls(_factory.CreateSkulls(_catalog.Skull, _catalog.SkullsAmount));
            _pool.AddPopUps(_factory.CreatePopUps(_catalog.PopUps, _bonusPlatform));
        }
    }
}
