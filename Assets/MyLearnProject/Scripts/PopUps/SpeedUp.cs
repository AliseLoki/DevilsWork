using Assets.MyLearnProject.Scripts.PlayerScripts;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public class SpeedUp : PopUp
    {
        protected override void ApplyEffect(Player player)
        {
            player.StartSpeedUp();    
        }
    }
}
