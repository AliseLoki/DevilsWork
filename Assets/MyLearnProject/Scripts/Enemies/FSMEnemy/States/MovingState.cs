using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class MovingState : IState
    {
        private readonly Transform _gate;
        private readonly Enemy _enemy;
        private readonly EnemyAnimator _animator;
        private readonly StateMachine _stateMachine;
        private readonly float _minDistance = 0.1f;
      
        public MovingState(Transform gate, Enemy enemy, EnemyAnimator animator, StateMachine stateMachine)
        {
            _gate = gate;
            _enemy = enemy;
            _animator = animator;
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            _enemy.EnemyCollider.enabled = true;
            _animator.SetMoveSpeed(_enemy.EnemySpeed);
            _animator.SetAnimationSpeed(_enemy.EnemySpeed / Mathf.Clamp(_enemy.EnemySpeed, 2f, 4f));
            _animator.SetWalkingAnimation(true);
        }

        public void Update()
        {
            if(Vector3.Distance(_enemy.transform.position, _gate.position) > _minDistance)
            {
                Vector3 direction = _gate.position - _enemy.transform.position;
                direction.y = 0;
                direction.Normalize();

                if (direction != Vector3.zero)
                {
                    _enemy.transform.rotation = Quaternion.LookRotation(-direction);
                }

                _enemy.transform.position = Vector3.MoveTowards(_enemy.transform.position, _gate.position, _enemy.EnemySpeed * Time.deltaTime);
            }
            else
            {
                _stateMachine.SetState<EscapingState>();
            }
        }

        public void Exit()
        {
            _enemy.EnemyCollider.enabled = false;
            _animator.SetWalkingAnimation(false);
        }
    }
}
