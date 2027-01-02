using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Enemies
{
    public class EnemyAnimator
    {
        private static readonly int IsBoilingHash = Animator.StringToHash("IsBoiling");
        private static readonly int IsJumpingHash = Animator.StringToHash("IsJumping");
        private static readonly int AnimationSpeedHash = Animator.StringToHash("AnimationSpeed");
        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        private static readonly int IsDyingHash = Animator.StringToHash("IsDying");
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        private readonly Animator _animator;

        public EnemyAnimator(Animator animator)
        {
            _animator = animator;
        }

        public void SetMoveSpeed(float moveSpeed) => _animator.SetFloat(MoveSpeedHash, moveSpeed);

        public void SetAnimationSpeed(float animationSpeed) => _animator.SetFloat(AnimationSpeedHash, animationSpeed);

        public void SetJumpingAnimation() => _animator.SetTrigger(IsJumpingHash);

        public void SetDyingAnimation() => _animator.SetTrigger(IsDyingHash);

        public void SetWalkingAnimation(bool isTrue) => _animator.SetBool(IsWalkingHash, isTrue);

        public void SetBoilingAnimation(bool isTrue) => _animator.SetBool(IsBoilingHash,isTrue);
    }
}
