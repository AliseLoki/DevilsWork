using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public abstract class SceneEntryPoint : MonoBehaviour
    {
        public abstract void Init(GameSession gameSession);
    }
}
