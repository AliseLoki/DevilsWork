using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Data
{
    [Serializable]
    public class PlayerData
    {
        //ENCAPSULLATION ->
        // Heart and Score
        [SerializeField, Min(1)] private int _maxHeart = 13;
        private int _heart;
        private int _score;

        public event Action HeartsFinished;

        public int Heart
        {
            get => _heart;
            set
            {
                _heart = Mathf.Clamp(value, 0, _maxHeart);

                if (_heart == 0)
                {
                    HeartsFinished?.Invoke();
                }
            }
        }

        public int Score
        {
            get => _score;
            set => _score = Mathf.Max(0, value);
        }

        public void ResetHearts() => _heart = _maxHeart;
    }
}
