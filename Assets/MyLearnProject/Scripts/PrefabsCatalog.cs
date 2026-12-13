using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    [CreateAssetMenu()]
    public class PrefabsCatalog : ScriptableObject
    {
        [Header("Prefabs")]
        [SerializeField] private Enemy _enemy;
        [SerializeField] private Skull _skull;
        //[SerializeField] private PopUp _popUp;



        [Header("Data")]
        [SerializeField] private int _enemiesAmount = 5;
        [SerializeField] private int _skullsAmount = 5;



        public Enemy Enemy => _enemy;
        public Skull Skull => _skull;
       // public PopUp PopUp => _popUp;

        public int EnemiesAmount => _enemiesAmount;
        public int SkullsAmount => _skullsAmount;

    }
}
