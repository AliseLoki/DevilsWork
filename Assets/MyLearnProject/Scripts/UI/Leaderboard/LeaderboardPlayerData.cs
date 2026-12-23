using System;

namespace Assets.MyLearnProject.Scripts.UI.Leaderboard
{
    [Serializable]
    public class LeaderboardPlayerData
    {
        private string _name;
        private int _skulls;
        private int _waves;

        public string Name => _name;
        public int Skulls => _skulls;
        public int Waves => _waves;

        public LeaderboardPlayerData(string name, int skulls, int waves)
        {
            _name = name;
            _skulls = skulls;
            _waves = waves;
        }

        public void RewriteData(int skulls, int waves)
        {
            if (skulls > _skulls || waves > _waves)
            {
                _skulls = skulls;
                _waves = waves;
            }
        }
    }
}
