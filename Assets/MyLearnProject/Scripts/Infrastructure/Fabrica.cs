using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Fabrica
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

        private void CreateNewEnemy(AudioSystem audio, Enemy enemyPrefab, List<Enemy> enemies, Transform point)
        {
            var newEnemy = Object.Instantiate(enemyPrefab);
            newEnemy.InitPrefab(audio, point);
            enemies.Add(newEnemy);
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

        public Skull CreateNewSkull(Skull skullPrefab)
        {
            return Object.Instantiate(skullPrefab);
        }
    }
}
