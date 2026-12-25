using Assets.MyLearnProject.Scripts.Data;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.DI;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Controllers;
using Assets.MyLearnProject.Scripts.Infrastructure.Spawning;
using Assets.MyLearnProject.Scripts.PlayerScripts;
using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.EntryPoint
{
    public class GameEntryPoint : SceneEntryPoint
    {
        [SerializeField] private AudioSystem _audio;
        [SerializeField] private PrefabsCatalog _catalog;
        [SerializeField] private Spawner _spawner;
        [SerializeField] private Player _player;
        [SerializeField] private GameUI _ui;
        [SerializeField] private PlayerData _playerData = new();

        private GameManager _gameManager;

        public override void Init(DIContainer di)
        {
            Pool pool = new();
            Factory factory = new();

            _spawner.Init(pool, factory, _catalog, _audio);

            _gameManager = new(_playerData, _player, _spawner, _ui, di.Resolve<SaveService>(), di.Resolve<GameSession>());
            _gameManager.Init();
        }

        private void OnDestroy() => 
            _gameManager?.UnsubscribeFromEvents();
    }
}
