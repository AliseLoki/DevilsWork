using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.UI.Leaderboard
{
    public class LB : MonoBehaviour
    {
        [SerializeField] private LeaderboardRow _lbRow;
        [SerializeField] private List<LeaderboardRow> _rows = new();

        private readonly int _maxRows = 6;

        private void Init(List<LeaderboardPlayerData> data)
        {
            ShowLeaderboard(data);
        }

        public void ShowLeaderboard(List<LeaderboardPlayerData> data)
        {
            for (int i = 0; i < Mathf.Min(data.Count,_maxRows); i++)
            {
                LeaderboardRow row = Instantiate(_lbRow, this.transform);
                row.Init(i+1, data[i].Name, data[i].Waves, data[i].Skulls);
                _rows.Add(row);
            }
        }
    }
}
