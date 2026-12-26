using System;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class BoilingState : IState
    {
        private readonly int _maxEscapeDelay = 5;
        private readonly int _minEscapeDelay = 0;
        private readonly int _moveUpCount = 10;

         private readonly float _height = 0.5f;
      private readonly float _stickingOutDuration = 0.5f;

        private readonly EnemyAnimator _animator;

        public BoilingState(EnemyAnimator animator)
        {
            _animator = animator;
        }

        public void Enter()
        {
            int pause = UnityEngine.Random.Range(_minEscapeDelay, _maxEscapeDelay);
            //потом перейти в апдейт

            _animator.SetEscapingAnimation();
        }

       

        public void Update(Transform transform)
        {
            MoveUpDown(_height, transform);
        }

        public void Exit()
        {
            
        }

        private void MoveUpDown(float height,Transform transform)
        {
            transform.position = new(transform.position.x, transform.position.y + height, transform.position.z);
        }

        public void Update()
        {
            throw new NotImplementedException();
        }
    }
}
