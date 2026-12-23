using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class EntryPoint : MonoBehaviour
    {
        private IEnumerator Start()
        {
            // экран загрузки
            // инициализация DI
            //UI
            //Services сохраненеия и прочее
            // Загрузка сцен

            //но сделать так, что если нет в сцене игры инициализации создать лбъект для этого

            var loadingDuration = 3f;

            while(loadingDuration > 0)
            {
                loadingDuration -= Time.deltaTime;
                Debug.Log("Loading...");
                yield return null;
            }

            Debug.Log("All Services have been initialized ! ");
            SceneManager.LoadScene("1");
        }
    }
}
