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

        public void CanMove(bool canMove) =>
            _canMove = canMove;

        private void MoveCursor()
        {
            if (_canMove && Mouse.current != null)
                transform.position = Mouse.current.position.ReadValue();
        }
    }
}
