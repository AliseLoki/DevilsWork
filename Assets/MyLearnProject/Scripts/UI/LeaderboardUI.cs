using UnityEngine;
using UnityEngine.UI;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class LeaderboardUI : MonoBehaviour
    {
        [SerializeField] private Button _easy;
        [SerializeField] private Button _medium;
        [SerializeField] private Button _hard;

        private void Awake()
        {
            //_leaderboardPanel.SetActive(false);
            _easy.onClick.AddListener(ShowLeaders);
            _medium.onClick.AddListener(ShowLeaders);
            _hard.onClick.AddListener(ShowLeaders);
           // _leaderboard.onClick.AddListener(ShowLeaderboard);
        }

        private void ShowLeaders()
        {

        }
    }
}
