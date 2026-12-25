using Assets.MyLearnProject.Scripts.DI;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.EntryPoint
{
    public abstract class SceneEntryPoint : MonoBehaviour
    {
        public abstract void Init(DIContainer diContainer);
    }
}
