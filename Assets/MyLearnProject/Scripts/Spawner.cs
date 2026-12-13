using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Spawner : MonoBehaviour
    {
        [Header("ObjectsPools")]
        [SerializeField] private List<PopUp> _popUpsPool;
        [SerializeField] private List<Skull> _scullsPool;
        [SerializeField] private List<Enemy> _enemiesPool;

        [Header("PrefabsToSpawn")]
        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private Skull _scullPrefab;
        [SerializeField] private List<PopUp> _popUps;

        [Header("ObjectsInTheScene")]
        [SerializeField] private AudioSystem _audioSystem;
        [SerializeField] private Player _player;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private GameObject _bonusPlatform;
        [SerializeField] private List<Transform> _cauldron;
        [SerializeField] private List<Transform> _gates;

        [Header("Variables")]
        [SerializeField] private int _enemiesAmount = 5;
        [SerializeField] private int _gatesAmount = 2;
        [SerializeField] private int _scullsAmount;
        [SerializeField] private float _enemiesWave = 1;
        [SerializeField] private float _speedModifier = 0.3f;
        [SerializeField] private float _bonusHeightOffset = 0.2f;
        [SerializeField] private int _maxPopUpAmount = 5;

        public void StartGame()
        {
        //    SpawnSculls();
        //    SpawnEnemies();
        //    SpawnPopUps();
        //    ActivatePopUp();
        }

        //private void OnEnemyKilled(Enemy enemy)
        //{
        //    ActivateScull(enemy.transform);

        //    if (!CheckActiveEnemies()) ActivateEnemies();
        //}

        //private bool CheckActiveEnemies()
        //{
        //    foreach (var enemy in _enemiesPool)
        //    {
        //        if (enemy.gameObject.activeSelf)
        //            return true;
        //    }

        //    return false;
        //}

        //private void SpawnEnemies()
        //{
        //    for (int i = 0; i < _enemiesAmount; i++)
        //    {
        //        Enemy enemy = Instantiate(_enemyPrefab);
        //        _enemiesPool.Add(enemy);

        //        _enemiesPool[i].Init(_gates[Random.Range(0, _gatesAmount)], _enemiesWave, _audioSystem);
        //        _enemiesPool[i].transform.position = _cauldron[i].position;
        //        _enemiesPool[i].EnemyKilled += OnEnemyKilled;
        //        _enemiesPool[i].EnemyEscaped += OnEnemyEscaped;
        //    }
        //}

        //private void OnEnemyEscaped()
        //{
        //    _gameManager.UpdateHearts();
        //    if (!CheckActiveEnemies()) ActivateEnemies();
        //}

        //private void SpawnSculls()
        //{
        //    for (int i = 0; i < _scullsAmount; i++)
        //    {
        //        Skull scull = Instantiate(_scullPrefab);
        //        _scullsPool.Add(scull);
        //        _scullsPool[i].gameObject.SetActive(false);
        //    }
        //}

        //private void ActivateScull(Transform skullTransform)
        //{
        //    Skull newScull = null;

        //    foreach (var scull in _scullsPool)
        //    {
        //        if (!scull.gameObject.activeSelf)
        //        {
        //            scull.transform.position = skullTransform.position;
        //            scull.gameObject.SetActive(true);
        //            newScull = scull;
        //            return;
        //        }
        //    }

        //    if (newScull == null)
        //    {
        //        Skull scull = Instantiate(_scullPrefab);
        //        scull.transform.position = skullTransform.position;
        //        _scullsPool.Add(scull);
        //        scull.gameObject.SetActive(true);
        //    }
        //}

        //private void ActivateEnemies()
        //{
        //    _enemiesWave += _speedModifier;
        //    ActivatePopUp();

        //    for (int i = 0; i < _enemiesPool.Count; i++)
        //    {
        //        _enemiesPool[i].Init(_gates[Random.Range(0, _gatesAmount)], _enemiesWave, _audioSystem);
        //        _enemiesPool[i].transform.position = _cauldron[i].position;
        //        _enemiesPool[i].gameObject.SetActive(true);
        //    }
        //}

        private void SpawnPopUps()
        {
            while (_popUpsPool.Count < _maxPopUpAmount)
            {
                foreach (var item in _popUps)
                {
                    var newPopUp = Instantiate(item);
                    newPopUp.gameObject.SetActive(false);
                    _popUpsPool.Add(newPopUp);

                    if (_popUpsPool.Count == _maxPopUpAmount)
                    {
                        return;
                    }
                }

            }
        }

        private void ActivatePopUp()
        {
            if (CountActivePopUps() < _bonusPlatform.transform.childCount)
            {
                var newPopUp = ChooseInactivePopUp();

                if (newPopUp != null)
                {
                    newPopUp.transform.position = ChooseSpawnPose().position;
                    newPopUp.gameObject.SetActive(true);
                }
            }
        }

        private PopUp ChooseInactivePopUp()
        {
            foreach (PopUp item in _popUpsPool)
            {
                if (!item.gameObject.activeSelf)
                {
                    return item;
                }
            }
            return null;
        }

        private int CountActivePopUps()
        {
            int activePopUps = 0;
            foreach (var item in _popUpsPool)
            {
                if (item.gameObject.activeSelf)
                {
                    activePopUps++;
                }
            }
            return activePopUps;
        }

        private Transform ChooseSpawnPose()
        {
            foreach (Transform child in _bonusPlatform.transform)
            {
                bool isOccupied = false;

                foreach (var popUp in _popUpsPool)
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
    }
}
