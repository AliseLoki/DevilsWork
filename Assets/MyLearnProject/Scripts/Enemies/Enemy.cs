using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.Enemies.FSMEnemy;
using Assets.MyLearnProject.Scripts.Environment;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using System;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private AudioClip _deathSound;
        [SerializeField] private AudioClip _escapeSound;
        [SerializeField] private float _volume;
        [SerializeField] private Animator _animator;
        [SerializeField] private CapsuleCollider _collider;
        [SerializeField] private int _heightChangeValue = 5;
        [SerializeField] private int _moveUpCount = 10;
        [SerializeField] private float _enemySpeed = 2f;
        [SerializeField] private float _baseEnemySpeed = 2f;
        [SerializeField] private float _speedModifier = 0.3f;

        [SerializeField] private float _minDistance = 0.1f;
        [SerializeField] private float _height = 0.5f;
        [SerializeField] private float _stickingOutDuration = 0.5f;
        [SerializeField] private float _heightMultiplier = 2;
        [SerializeField] private float _deactivateTime = 3;
        [SerializeField] private int _maxEscapeDelay = 5;
        [SerializeField] private int _minEscapeDelay = 0;

        private readonly float _jumpHeight = 6;
        private readonly float _jumpDistance = 4;
        private readonly float _jumpDuration = 2f;

        private EnemyAnimator _enemyAnimator;
        private Transform _gatesTransform;
        private AudioSystem _audioSystem;
        private Transform _startTransform;
        private bool _isDying;

        public event Action<Enemy> EnemyKilled;
        public event Action EnemyEscaped;

        private void Awake()
        {
            _enemyAnimator = new(_animator);
        }

        private void OnEnable()
        {
            _enemyAnimator.SetMoveSpeed(_enemySpeed);
            _enemyAnimator.SetAnimationSpeed(_enemySpeed / Mathf.Clamp(_enemySpeed, 2f, 4f));
            _isDying = false;
            _collider.enabled = true;
            int pause = UnityEngine.Random.Range(_minEscapeDelay, _maxEscapeDelay);
            Invoke(nameof(StartEscapingLoop), pause);
        }

        private void OnDisable()
        {
            CancelInvoke();
            StopAllCoroutines();
        }

        public void InitPrefab(AudioSystem audioSystem, Transform spawnPos)
        {
            _audioSystem = audioSystem;
            _startTransform = spawnPos;
        }

        public void InitGates(Transform gate)
        {
            _gatesTransform = gate;
        }

        public void UpdatePosition()
        {
            transform.position = _startTransform.position;
        }

        public void IncreaseSpeed(int wave)
        {
            _enemySpeed = _baseEnemySpeed + _speedModifier * (wave - 1);
        }

        public void Init(Transform gates, float waveNumber, AudioSystem audioSystem)
        {
            _audioSystem = audioSystem;
            _gatesTransform = gates;
            _enemySpeed *= waveNumber;
        }

        public void Die()
        {
            _collider.enabled = false;
            _isDying = true;
            _enemyAnimator.SetDyingAnimation();
            Invoke(nameof(DeactivateEnemy), _deactivateTime);
        }

        private void StartEscapingLoop()
        {
            _enemyAnimator.SetEscapingAnimation();
            StartCoroutine(MoveUpRoutine(_height, _stickingOutDuration));
        }

        private void DeactivateEnemy()
        {
            _audioSystem.PlaySoundEffect(_deathSound, _volume);
            gameObject.SetActive(false);
            EnemyKilled?.Invoke(this);
        }

        private IEnumerator MoveUpRoutine(float height, float duration)
        {
            for (int i = 0; i < _moveUpCount; i++)
            {
                if (i == _heightChangeValue) height *= _heightMultiplier;

                MoveUpDown(height);
                yield return new WaitForSeconds(duration);
                MoveUpDown(-height);
                yield return new WaitForSeconds(duration);
            }

            StartCoroutine(JumpRoutine());
        }

        private IEnumerator JumpRoutine()
        {
            _enemyAnimator.SetJumpingAnimation();
            Vector3 startPos = transform.position;
            Vector3 direction = (_gatesTransform.position - transform.position);
            direction.y = 0;
            direction.Normalize();
            Vector3 endPos = startPos + direction * _jumpDistance;
            float elapsedTime = 0;

            while (elapsedTime < _jumpDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / _jumpDuration);
                Vector3 pos = Vector3.Lerp(startPos, endPos, t);
                pos.y += 4 * _jumpHeight * t * (1 - t);
                transform.position = pos;
                yield return null;
            }

            StartCoroutine(EscapeRoutine());
        }

        private IEnumerator EscapeRoutine()
        {
            _enemyAnimator.SetWalkingAnimation();

            while (Vector3.Distance(transform.position, _gatesTransform.position) > _minDistance)
            {
                if (_isDying)
                {
                    yield break;
                }

                Vector3 direction = (_gatesTransform.position - transform.position).normalized;
                direction.y = 0;

                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(-direction);
                }

                transform.position = Vector3.MoveTowards(transform.position, _gatesTransform.position, _enemySpeed * Time.deltaTime);
                yield return null;
            }

          _gatesTransform.GetComponent<Gate>().EscapeSmoke.Play();
            _audioSystem.PlaySoundEffect(_escapeSound, _volume);
            gameObject.SetActive(false);
            EnemyEscaped?.Invoke();
        }

        private void MoveUpDown(float height)
        {
            transform.position = new(transform.position.x, transform.position.y + height, transform.position.z);
        }

        public void SetDifficulty(Difficulty value)
        {
            _speedModifier *= (int)value;
        }
    }
}
