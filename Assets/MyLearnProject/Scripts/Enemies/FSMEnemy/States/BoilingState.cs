using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class BoilingState : IState
    {
        private readonly float _maxEscapeDelay = 5;
        private readonly float _minEscapeDelay = 0;
        private readonly float _height = 0.5f;
        private readonly float _stickingOutDuration = 0.5f;
        private readonly int _moveUpCount = 10;

        private readonly StateMachine _stateMachine;
        private readonly Enemy _enemy;
        private readonly EnemyAnimator _animator;
        private readonly CoroutineRunner _coroutineRunner;
        private Coroutine _coroutine;

        public BoilingState(EnemyAnimator animator, CoroutineRunner coroutineRunner, Enemy enemy, StateMachine stateMachine)
        {
            _animator = animator;
            _coroutineRunner = coroutineRunner;
            _enemy = enemy;
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            _enemy.EnemyCollider.enabled = false;
            float pause = Random.Range(_minEscapeDelay, _maxEscapeDelay);
            _coroutine = _coroutineRunner.StartCoroutine(MoveUpRoutine(_height, _stickingOutDuration, pause, _enemy.transform));
        }

        private IEnumerator MoveUpRoutine(float height, float duration, float delay, Transform transform)
        {
            yield return new WaitForSeconds(delay);
            _animator.SetBoilingAnimation(true);

            for (int i = 0; i < _moveUpCount; i++)
            {
                MoveUpDown(height, transform);
                yield return new WaitForSeconds(duration);
                MoveUpDown(-height, transform);
                yield return new WaitForSeconds(duration);
            }

            _stateMachine.SetState<JumpingState>();
        }

        public void Update() { }

        public void Exit()
        {
            _animator.SetBoilingAnimation(false);

            if (_coroutine == null) return;

            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        private void MoveUpDown(float height, Transform transform) =>
            transform.position = new(transform.position.x, transform.position.y + height, transform.position.z);
    }
}
