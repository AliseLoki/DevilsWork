using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Environment
{
    public class Gate : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _escapeSmoke;

        public ParticleSystem EscapeSmoke => _escapeSmoke;
    }
}
