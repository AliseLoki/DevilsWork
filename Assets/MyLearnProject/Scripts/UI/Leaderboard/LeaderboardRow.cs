using TMPro;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.UI.Leaderboard
{
    public class LeaderboardRow :MonoBehaviour
    {
        [SerializeField] private TMP_Text _number;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _waves;
        [SerializeField] private TMP_Text _skulls;

        public void Init(int number, string name, int waves, int skulls)
        {
            _number.SetText("0",number);
            _name.text = name;
            _waves.SetText("0",waves);
            _skulls.SetText("0",skulls);
        }
    }
}
