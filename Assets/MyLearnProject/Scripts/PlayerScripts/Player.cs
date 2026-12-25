using Assets.MyLearnProject.Scripts.Enemies;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.PopUps;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.MyLearnProject.Scripts.PlayerScripts
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private InputAction _moveAction;
        [SerializeField] private Animator _animator;
        [SerializeField] private AnimationClip _attackClip;
        [SerializeField] private AudioSystem _audioSystem;
        [SerializeField] private ParticleSystem _particleSystem;

        private bool _isAttacking;

        private Coroutine _speedUpRoutine;
        private PlayerAnimator _playerAnimator;
        private PlayerMover _playerMover;

        public event Action SkullIsPicked;
        public event Action HeartIsPicked;

        private void Awake()
        {
            _playerAnimator = new(_animator);
            _playerMover = new(_playerAnimator, _particleSystem);
        }

        private void OnEnable()
        {
            _moveAction.Enable();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            ResetPlayer();
        }

        private void Update()
        {
            if (!_isAttacking)
            {
                _playerMover.MovePlayer(_moveAction.ReadValue<Vector2>(), transform);
            }

            _playerMover.KeepPlayerInBounds(transform);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (!isActiveAndEnabled) { return; }

            if (other.TryGetComponent(out PopUp popUp))
            {
                PickUpPopUp(popUp);
            }

            if (other.TryGetComponent(out Enemy enemy))
            {
                Attack(enemy);
            }
        }

        public void StartSpeedUp()
        {
            _speedUpRoutine ??= StartCoroutine(_playerMover.SpeedUpRoutine(() => _speedUpRoutine = null));
        }

        public void PickUpSkull()
        {
            SkullIsPicked?.Invoke();
        }

        public void PickUpHeart()
        {
            HeartIsPicked?.Invoke();
        }

        private void PickUpPopUp(PopUp popUp)
        {
            _audioSystem.PlaySoundEffect(popUp.PickUpSound, popUp.Volume);
            popUp.Use(this);
        }

        private void Attack(Enemy enemy)
        {
            if (_isAttacking) { return; }

            _audioSystem.PlayAttackEffect();
            _isAttacking = true;
            _playerMover.TurnTo(enemy.transform, transform);
            _playerAnimator.SetAttackAnimation();
            enemy.Die();
            Invoke(nameof(ChangeAttackState), _attackClip.length);
        }

        private void ChangeAttackState()
        {
            _isAttacking = false;
        }

        private void ResetPlayer()
        {
            _playerAnimator.SetFlySpeed(1);
            CancelInvoke();
            StopAllCoroutines();
            _speedUpRoutine = null;
            ChangeAttackState();
            _playerAnimator.ResetAttackAnimation();
        }
    }
}

