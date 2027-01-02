using Assets.MyLearnProject.Scripts.Data.Enums;
using Assets.MyLearnProject.Scripts.Enemies.FSMEnemy;
using Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States;
using Assets.MyLearnProject.Scripts.Environment;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private AudioClip _deathSound;
        [SerializeField] private AudioClip _escapeSound;
        [SerializeField] private Animator _animator;
        [SerializeField] private CapsuleCollider _collider;
        [SerializeField] private float _volume;
        [SerializeField] private float _enemySpeed = 2f;
        [SerializeField] private float _baseEnemySpeed = 2f;
        [SerializeField] private float _speedModifier = 0.3f;
       
        public float EnemySpeed =>_enemySpeed;
        public CapsuleCollider EnemyCollider => _collider;
        public AudioClip DeathSound=> _deathSound;
        public AudioClip EscapeSound=> _escapeSound;
        public float Volume => _volume;

        private CoroutineRunner _coroutineRunner;
        private StateMachine _stateMachine;
        private EnemyAnimator _enemyAnimator;
        private Transform _gatesTransform;
        private AudioSystem _audioSystem;
        private Transform _startTransform;
       
        public event Action<Enemy> EnemyKilled;
        public event Action EnemyEscaped;

        private void Awake()
        {
            _enemyAnimator = new(_animator);
            _stateMachine = new StateMachine();
            _stateMachine.AddState(new BoilingState(_enemyAnimator, _coroutineRunner, this, _stateMachine));
            _stateMachine.AddState(new JumpingState(_gatesTransform, transform, _enemyAnimator, _stateMachine));
            _stateMachine.AddState(new MovingState(_gatesTransform, this, _enemyAnimator, _stateMachine));
            _stateMachine.AddState(new EscapingState(this,_audioSystem,_gatesTransform.GetComponent<Gate>()));
            _stateMachine.AddState(new DyingState(this,_enemyAnimator,_coroutineRunner,_audioSystem));
            _stateMachine.SetState<BoilingState>();

        }

        private void Update()
        {
            _stateMachine.Update();
        }

        public void InitPrefab(AudioSystem audioSystem, Transform spawnPos, CoroutineRunner coroutineRunner)
        {
            _audioSystem = audioSystem;
            _startTransform = spawnPos;
            _coroutineRunner = coroutineRunner;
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

        public void StartEnemyBehaviour()
        {
            _stateMachine?.SetState<BoilingState>();
        }

        public void Die()
        {
            _stateMachine.SetState<DyingState>();
        }

        public void Escape()
        {
            EnemyEscaped?.Invoke();
        }

        public void SetDifficulty(Difficulty value)
        {
            _speedModifier *= (int)value;
        }

        public void DeactivateEnemy()
        {
            this.gameObject.SetActive(false);
            EnemyKilled?.Invoke(this);
        }
    }
}
