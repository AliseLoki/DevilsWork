using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.MyLearnProject.Scripts.UI.Leaderboard
{
    public class LeaderboardService
    {

        private LeaderboardData _data;

        public LeaderboardService()
        {
            _data = new LeaderboardData();
        }

        public void AddResult(int difficulty, LeaderboardPlayerData data)
        {
            List<LeaderboardPlayerData> lb = _data.GetResults(difficulty);

            //bool hasData = false;

            foreach (LeaderboardPlayerData lbData in lb)
            {
                if(lbData.Name == data.Name)
                {
                    lbData.RewriteData(data.Skulls,data.Waves);
                   
                }
                else
                {

                }
            }
        }
    }
}
