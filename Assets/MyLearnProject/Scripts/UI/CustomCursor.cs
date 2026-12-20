using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.MyLearnProject.Scripts.UI
{
    public class CustomCursor : MonoBehaviour
    {
        private bool _canMove = true;

        private void Awake()
        {
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            MoveCursor();
        }

        public void StopMoving()
        {
            _canMove = false;
        }

        private void MoveCursor()
        {
            if (_canMove)
                transform.position = Mouse.current.position.ReadValue();
        }
    }
}
