using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.DataPersistence;
using System;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Controllers
{
    public class GameSession
    {
        private Difficulty _currentDifficulty = Difficulty.Easy;

        private SaveData _saveData;

        public SaveData SaveData => _saveData;

        public Difficulty Difficulty => _currentDifficulty;

        public void StartNewGame(Difficulty difficulty)
        {
            if (!Enum.IsDefined(typeof(Difficulty), difficulty))
                throw new ArgumentOutOfRangeException(nameof(difficulty));

            _currentDifficulty = difficulty;
            _saveData = null;
        }

        public void ContinueGame(SaveData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!data.IsValid())
                throw new ArgumentException("Invalid data.", nameof(data));

            _saveData = data;
            _currentDifficulty = data.Difficulty;
        }
    }
}

