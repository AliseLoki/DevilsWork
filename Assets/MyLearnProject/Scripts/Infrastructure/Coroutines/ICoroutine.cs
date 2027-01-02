using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure.Coroutines
{
    public interface ICoroutine
    {
        Coroutine StartCoroutine(IEnumerator routine);
        void StopCoroutine(Coroutine routine);
    }
}
