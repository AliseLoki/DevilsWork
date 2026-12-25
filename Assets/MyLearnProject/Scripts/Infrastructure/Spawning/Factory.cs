using Assets.MyLearnProject.Scripts.Enemies;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.PopUps;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Spawning
{
    public class Factory
    {
        public List<Enemy> CreateEnemies(AudioSystem audio, List<Transform> positions, Enemy enemyPrefab)
        {
            List<Enemy> enemies = new();
            enemyPrefab.gameObject.SetActive(false);

            foreach (Transform point in positions)
            {
                CreateNewEnemy(audio, enemyPrefab, enemies, point);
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

            while (popups.Count < bonusPlatform.childCount)
            {
                foreach (var prefab in popUpsPrefabs)
                {
                    CreatePopUp(popups, prefab);

                    if (popups.Count == bonusPlatform.childCount)
                    {
                        return popups;
                    }
                }
            }

            return popups;
        }

        private void CreateNewEnemy(AudioSystem audio, Enemy enemyPrefab, List<Enemy> enemies, Transform point)
        {
            var newEnemy = Object.Instantiate(enemyPrefab);
            newEnemy.InitPrefab(audio, point);
            enemies.Add(newEnemy);
        }

        private void CreatePopUp(List<PopUp> popups, PopUp prefab)
        {
            prefab.gameObject.SetActive(false);
            PopUp newPopUp = Object.Instantiate(prefab);
            popups.Add(newPopUp);
        }
    }
}
