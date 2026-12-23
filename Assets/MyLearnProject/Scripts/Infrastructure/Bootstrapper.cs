using Assets.MyLearnProject.Scripts.DataPersistance;
using Assets.MyLearnProject.Scripts.DI;
using Assets.MyLearnProject.Scripts.UI.Leaderboard;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Bootstrapper : MonoBehaviour
    {
        private DIContainer _container;

        private void Awake()
        {
            RegisterServices();
            DontDestroyOnLoad(this.gameObject);
        }

        private void RegisterServices()
        {
            _container = new();
            SaveService saveService = new ();
            _container.Register(saveService);
            GameSession gameSession = new();
            _container.Register(gameSession);
            LeaderboardService leaderboardService = new();
            _container.Register(leaderboardService);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            SceneManager.LoadScene(1);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            if (scene.buildIndex == 0) return;

            SceneEntryPoint entryPoint = FindAnyObjectByType<SceneEntryPoint>();

            if (entryPoint == null)
                throw new InvalidOperationException($"SceneEntryPoint not found in scene '{scene.name}'.");

            entryPoint.Init(_container);
        }
    }
}
