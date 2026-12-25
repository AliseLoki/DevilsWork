using System;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PlayerScripts
{
    public class PlayerMover
    {
        private readonly float _baseSpeed = 5f;
        private readonly float _turnSpeed = 30;
        private readonly float _xBound = 24;
        private readonly float _zBound = 10;
        private readonly int _speedModifier = 2;
        private readonly int _speedUpDuration = 5;

        private float _moveSpeed;

        private readonly PlayerAnimator _animator;
        private readonly ParticleSystem _particle;

        public PlayerMover(PlayerAnimator animator,ParticleSystem particle)
        {
            _animator = animator;
            _particle = particle;
            _moveSpeed = _baseSpeed;
        }

        public void MovePlayer(Vector2 inputVector, Transform playerTransform)
        {
            inputVector.Normalize();
            Vector3 moveVector = new(inputVector.x, 0, inputVector.y);

            if (moveVector != Vector3.zero)
            {
                _animator.SetWalkAnimation(true);
                Quaternion targetRotation = Quaternion.LookRotation(moveVector);
                playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRotation, _turnSpeed * Time.deltaTime);

                playerTransform.Translate(_moveSpeed * Time.deltaTime * moveVector, Space.World);
            }
            else
            {
                _animator.SetWalkAnimation(false);
            }
        }

        public void KeepPlayerInBounds(Transform playerTransform)
        {
            playerTransform.position = new(Mathf.Clamp(playerTransform.position.x, -_xBound, _xBound),
                playerTransform.position.y,
                Mathf.Clamp(playerTransform.position.z, -_zBound, _zBound));
        }

        public void TurnTo(Transform target, Transform playerTransform)
        {
            Vector3 lookDirection = target.position - playerTransform.position;
            lookDirection.y = 0;

            if (lookDirection != Vector3.zero)
            {
                playerTransform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        public IEnumerator SpeedUpRoutine(Action onCompleted)
        {
            _particle.Play();
            _moveSpeed = _baseSpeed * _speedModifier;
            _animator.SetFlySpeed(_speedModifier);
            yield return new WaitForSeconds(_speedUpDuration);
            ResetSpeedUp();
            onCompleted?.Invoke();
        }

        public void ResetSpeedUp()
        {
            _moveSpeed = _baseSpeed;
            _animator.SetFlySpeed(1);
            _particle.Stop();
        }
    }
}
