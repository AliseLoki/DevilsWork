using UnityEngine;

namespace Assets.MyLearnProject.Scripts.PlayerScripts
{
    public class PlayerAnimator
    {
        private static readonly int FlySpeedHash = Animator.StringToHash("FlySpeed");
        private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
        private readonly Animator _animator;

        public PlayerAnimator(Animator animator)
        {
            _animator = animator;
        }

        public void SetFlySpeed(float multiplier) => 
            _animator.SetFloat(FlySpeedHash, multiplier);

        public void SetWalkAnimation(bool isWalking) => 
            _animator.SetBool(IsWalkingHash, isWalking);

        public void SetAttackAnimation()
        {
            _animator.SetTrigger(IsAttackingHash);
            _animator.SetBool(IsWalkingHash, false);
        }

        public void ResetAttackAnimation()
        {
            _animator.ResetTrigger(IsAttackingHash);
            _animator.SetBool(IsWalkingHash, false);
        }
    }
}
