using Assets.MyLearnProject.Scripts.Infrastructure.Audio;
using Assets.MyLearnProject.Scripts.Infrastructure.Coroutines;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class DyingState : IState
    {
        private readonly Enemy _enemy;
        private readonly EnemyAnimator _animator;
        private readonly CoroutineRunner _coroutineRunner;
        private readonly AudioSystem _audio;
        private readonly float _pause = 1;
        private Coroutine _coroutine;

        public DyingState(Enemy enemy, EnemyAnimator animator, CoroutineRunner coroutineRunner, AudioSystem audio)
        {
            _enemy = enemy;
            _animator = animator;
            _coroutineRunner = coroutineRunner;
            _audio = audio;
        }

        public void Enter()
        {
            _animator.SetDyingAnimation();
            _coroutine = _coroutineRunner.StartCoroutine(DyingRoutine());
        }

        public void Update() { }

        public void Exit()
        {

            if (_coroutine == null) return;

            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        private IEnumerator DyingRoutine()
        {
            yield return new WaitForSeconds(_pause);
            _audio.PlaySoundEffect(_enemy.DeathSound, _enemy.Volume);
            yield return new WaitForSeconds(_pause*2);
            _enemy.DeactivateEnemy();
        }
    }
}
