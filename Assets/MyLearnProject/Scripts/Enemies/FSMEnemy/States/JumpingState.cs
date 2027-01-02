using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class JumpingState : IState
    {
        private readonly Transform _gate;
        private readonly Transform _enemy;
        private readonly EnemyAnimator _animator;
        private readonly StateMachine _stateMachine;
        private readonly float _jumpHeight = 4;
        private readonly float _jumpDistance = 3;
        private readonly float _jumpDuration = 1.5f;
        private Vector3 _startPos;
        private Vector3 _endPos;
        private float _elapsedTime = 0;

        public JumpingState(Transform gate, Transform enemy, EnemyAnimator animator, StateMachine stateMachine)
        {
            _gate = gate;
            _enemy = enemy;
            _animator = animator;
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            _elapsedTime = 0;
            _startPos = _enemy.position;

            Vector3 direction = _gate.position - _enemy.position;
            direction.y = 0;
            direction.Normalize();

            _endPos = _startPos + direction * _jumpDistance;
            _animator.SetJumpingAnimation();
        }

        public void Update()
        {
            _elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsedTime / _jumpDuration);
            Vector3 pos = Vector3.Lerp(_startPos, _endPos, t);
            pos.y += 4 * _jumpHeight * t * (1 - t);
            _enemy.position = pos;

            if (_elapsedTime >= _jumpDuration) _stateMachine.SetState<MovingState>();
        }

        public void Exit() { }
    }
}
