using Assets.MyLearnProject.Scripts.DataPersistance;
using Assets.MyLearnProject.Scripts.DI;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class GameEntryPoint : SceneEntryPoint
    {
        [SerializeField] private GameManager _gameManager;

        public override void Init(DIContainer di)
        {
            _gameManager.Init(di.Resolve<GameSession>(), di.Resolve<SaveService>());
        }
    }
}
