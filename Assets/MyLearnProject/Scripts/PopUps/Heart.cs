using Assets.MyLearnProject.Scripts.PlayerScripts;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public class Heart : PopUp
    {
        protected override void ApplyEffect(Player player)
        {
            player.PickUpHeart();
        }
    }
}
