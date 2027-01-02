using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Coroutines
{
    public class CoroutineRunner : MonoBehaviour, ICoroutine
    {
        public new Coroutine StartCoroutine(IEnumerator routine)
        {
            return base.StartCoroutine( routine);
        }
    }
}
