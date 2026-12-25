using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public class Rotator: MonoBehaviour
    {
       [SerializeField] private float _rotationSpeed = 130;

        private void Update()
        {
            transform.Rotate(_rotationSpeed * Time.deltaTime * Vector3.up);
        }
    }
}
