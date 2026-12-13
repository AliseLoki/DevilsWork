using Assets.MyLearnProject.Scripts.Infrastructure;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private AudioSystem _audioSystem;
        //[SerializeField] private Spawner _spawner;
        [SerializeField] private EnemySpawner _enemySpawner;
        [SerializeField] private Player _player;
        [SerializeField] private UI _ui;

        [SerializeField] private int _score;
        [SerializeField] private int _heart;
        private int _maxHeart = 13;
        private Pool _pool;
        private Fabrica _fabrica;

        private void OnEnable()
        {
            Time.timeScale = 1;
            _heart = _maxHeart;
            _player.SkullIsPicked += OnScullIsPicked;
            _player.HeartIsPicked += OnHeartIsPicked;

            _enemySpawner.EnemyEscaped += OnEnemyEscaped;
        }

        private void OnDisable()
        {
            _player.SkullIsPicked -= OnScullIsPicked;
            _player.HeartIsPicked -= OnHeartIsPicked;

            _enemySpawner.EnemyEscaped -= OnEnemyEscaped;
        }

        private void Start()
        {
            _pool = new Pool();
            _fabrica = new Fabrica();

            _ui.StartGame(_score, _heart);
           // _spawner.StartGame();
            _enemySpawner.Init(_pool,_fabrica);
            _enemySpawner.StartGame();
        }

        private void OnEnemyEscaped()
        {
            UpdateHearts();
            //переписать в универсальный метод
        }

        private void OnHeartIsPicked()
        {
            _heart++;
            _ui.UpdateHeartTMP(_heart);
        }

        private void OnScullIsPicked()
        {
            _score++;
            _ui.UpdateSkullsTMP(_score);
        }

        public void UpdateHearts()
        {
            _heart--;
            _ui.UpdateHeartTMP(_heart);

            if (_heart <= 0)
            {
                _enemySpawner.StopGame();
                Time.timeScale = 0;
                _ui.ShowGameOverScreen();
            }

        }
    }
}
