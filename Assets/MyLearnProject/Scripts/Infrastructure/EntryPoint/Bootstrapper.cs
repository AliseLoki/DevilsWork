using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.DI;
using Assets.MyLearnProject.Scripts.Infrastructure.Controllers;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure.EntryPoint
{
    public class Bootstrapper : MonoBehaviour
    {
        private DIContainer _container;

        private void Awake()
        {
            RegisterServices();
            DontDestroyOnLoad(this.gameObject);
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
            SceneManager.LoadScene((int)SceneID.Menu);
        }

        private void RegisterServices()
        {
            _container = new();
            SaveService saveService = new();
            _container.Register(saveService);
            GameSession gameSession = new();
            _container.Register(gameSession);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
            if (scene.buildIndex == (int)SceneID.Bootstrap)
                return;

            SceneEntryPoint entryPoint = FindAnyObjectByType<SceneEntryPoint>();

            if (entryPoint == null)
                throw new InvalidOperationException($"SceneEntryPoint not found in scene '{scene.name}'.");

            entryPoint.Init(_container);
        }
    }
}
