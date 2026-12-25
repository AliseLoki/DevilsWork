using Assets.MyLearnProject.Scripts.Data.Enums;
using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.DataPersistence
{
    [Serializable]
    public class SaveData
    {
        [SerializeField] private Difficulty _difficulty;
        [SerializeField] private int _hearts;
        [SerializeField] private int _skulls;
        [SerializeField] private int _wave;

        public Difficulty Difficulty => _difficulty;
        public int Hearts => _hearts;
        public int Skulls => _skulls;
        public int Wave => _wave;

        public SaveData(Difficulty difficulty, int hearts, int skulls, int wave)
        {
            _difficulty = difficulty;
            _hearts = hearts;
            _skulls = skulls;
            _wave = wave;
        }

        public bool IsValid() =>
            Enum.IsDefined(typeof(Difficulty), _difficulty)
            && _hearts > 0
            && _skulls >= 0
            && _wave >= 1;
    }
}
