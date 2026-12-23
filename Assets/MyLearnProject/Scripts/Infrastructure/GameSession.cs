using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistence;
using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class GameSession
    {
        private Difficulty _currentDifficulty = Difficulty.Easy ;
       
        private SaveData _saveData;

        public SaveData SaveData => _saveData;

        public Difficulty Difficulty => _currentDifficulty;
      

        public void StartNewGame(Difficulty difficulty)
        {
            _currentDifficulty = difficulty;
            _saveData = null;
        }

        public void ContinueGame(SaveData data)
        {
            _saveData = data;
            _currentDifficulty = data.Difficulty;
        }
    }
}

