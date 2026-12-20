using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class MenuEntryPoint : SceneEntryPoint
    {
        [SerializeField] private MenuUI _ui;
        
        public override void Init(GameSession gameSession)
        {
            _ui.Init(gameSession);
        }
    }
}
