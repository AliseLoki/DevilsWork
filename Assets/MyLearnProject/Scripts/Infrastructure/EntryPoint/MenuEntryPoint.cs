using Assets.MyLearnProject.Scripts.DataPersistence;
using Assets.MyLearnProject.Scripts.DI;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Controllers;
using Assets.MyLearnProject.Scripts.UI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.EntryPoint
{
    public class MenuEntryPoint : SceneEntryPoint
    {
        [SerializeField] private MenuUI _menuUI;
        [SerializeField] private MenuAudio _audio;
        private MenuController _menuController;

        public override void Init(DIContainer diContainer)
        {
            _menuController = new(_audio, _menuUI, diContainer.Resolve<SaveService>(),
                diContainer.Resolve<GameSession>());
        }

        private void OnDestroy()
        {
            _menuController.Dispose();
        }
    }
}
