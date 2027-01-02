using Assets.MyLearnProject.Scripts.Enemies;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using Assets.MyLearnProject.Scripts.PopUps;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Spawning
{
    public class Factory
    {
        public List<Enemy> CreateEnemies(AudioSystem audio, List<Transform> positions, Enemy enemyPrefab, CoroutineRunner coroutineRunner)
        {
            List<Enemy> enemies = new();
            enemyPrefab.gameObject.SetActive(false);

            foreach (Transform point in positions)
            {
                enemies.Add(CreateNewEnemy(audio, enemyPrefab, point, coroutineRunner));
            }

            return enemies;
        }

        public List<Skull> CreateSkulls(Skull skullPrefab, int skullsAmount)
        {
            List<Skull> skulls = new();
            skullPrefab.gameObject.SetActive(false);

            for (int i = 0; i < skullsAmount; i++)
            {
                skulls.Add(CreateNewSkull(skullPrefab));
            }

            return skulls;
        }

        public Skull CreateNewSkull(Skull skullPrefab) =>
            Object.Instantiate(skullPrefab);

        public List<PopUp> CreatePopUps(IReadOnlyList<PopUp> popUpsPrefabs, Transform bonusPlatform)
        {
            List<PopUp> popups = new();

            if (popUpsPrefabs.Count == 0) return popups;

            for (int i = 0; i < bonusPlatform.childCount; i++)
            {
                int index = i % popUpsPrefabs.Count;
                popups.Add(CreatePopUp(popUpsPrefabs[index]));
            }

            return popups;
        }

        private Enemy CreateNewEnemy(AudioSystem audio, Enemy enemyPrefab, Transform point, CoroutineRunner coroutineRunner)
        {
            var newEnemy = Object.Instantiate(enemyPrefab);
            newEnemy.InitPrefab(audio, point,coroutineRunner);
            return newEnemy;
        }

        private PopUp CreatePopUp(PopUp prefab)
        {
            prefab.gameObject.SetActive(false);
            return Object.Instantiate(prefab);
        }
    }
}
