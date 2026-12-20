using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Bootstrapper : MonoBehaviour
    {
        private GameSession _gameSession;

        private void Awake()
        {
            _gameSession = new();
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
            SceneManager.LoadScene(1);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
        {
           
        }
    }
}
