using Assets.MyLearnProject.Scripts.DataPersistance;
using Assets.MyLearnProject.Scripts.DI;
using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class MenuEntryPoint : SceneEntryPoint
    {
        [SerializeField] private MenuUI _ui;
        
        public override void Init(DIContainer di)
        {
            _ui.Init(di.Resolve<GameSession>(),di.Resolve<SaveService>());
        }
    }
}
