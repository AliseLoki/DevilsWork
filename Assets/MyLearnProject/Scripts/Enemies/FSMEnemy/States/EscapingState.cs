using Assets.MyLearnProject.Scripts.Environment;
using Assets.MyLearnProject.Scripts.Infrastructure.Audio;

namespace Assets.MyLearnProject.Scripts.Enemies.FSMEnemy.States
{
    public class EscapingState : IState
    {
        private readonly Enemy _enemy;
        private readonly AudioSystem _audio;
        private readonly Gate _gate;

        public EscapingState(Enemy enemy, AudioSystem audio, Gate gate)
        {
            _enemy = enemy;
            _audio = audio;
            _gate = gate;
        }

        public void Enter()
        {
            _gate.EscapeSmoke.Play();
            _audio.PlaySoundEffect(_enemy.EscapeSound, _enemy.Volume);
            _enemy.gameObject.SetActive(false);
            _enemy.Escape();
        }

        public void Exit() { }

        public void Update() { }
    }
}
