using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Pool
    {
        private readonly List<Enemy> _enemies = new();
        private readonly List<Skull> _skulls = new();

        public List<Enemy> Enemies => _enemies;
        public List<Skull> Skulls => _skulls;

        public void AddEnemies(List<Enemy> enemies)
        {
            _enemies.AddRange(enemies);
        }

        public bool HasActiveEnemies()
        {
            foreach (var enemy in _enemies)
            {
                if (enemy.gameObject.activeSelf)
                    return true;
            }

            return false;
        }

        public void AddSkulls(List<Skull> skulls)
        {
            _skulls.AddRange(skulls);
        }

        public void AddSkull(Skull skull)
        {
            _skulls.Add(skull);
        }

        public Skull GetInactiveSkull()
        {
            foreach (var skull in _skulls)
            {
                if (!skull.gameObject.activeSelf)
                {
                    return skull;
                }
            }

            return null;
        }
    }
}
