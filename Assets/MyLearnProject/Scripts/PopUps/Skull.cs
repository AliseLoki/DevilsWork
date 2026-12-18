using Assets.MyLearnProject.Scripts.PlayerScripts;

namespace Assets.MyLearnProject.Scripts.PopUps
{
    public class Skull : PopUp
    {
        protected override void ApplyEffect(Player player)
        {
            player.PickUpSkull();
        }
    }
}
