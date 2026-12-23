using Assets.MyLearnProject.Scripts.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.UI.Leaderboard
{
    [Serializable]
    public class LeaderboardData
    {
        [SerializeField] private List<LeaderboardPlayerData> _easyResults = new();
        [SerializeField] private List<LeaderboardPlayerData> _medResults = new();
        [SerializeField] private List<LeaderboardPlayerData> _hardResults = new();

        public List<LeaderboardPlayerData> GetResults(int difficulty)
        {
            return difficulty == 1 ? _easyResults :
                   difficulty == 1 ? _medResults :
                                    _hardResults;
        }
    }
}
