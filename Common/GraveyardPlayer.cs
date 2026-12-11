using Terraria;
using Terraria.ModLoader;

namespace ToggleGraveyardVisualsAndMusic.Common
{
    public class GraveyardPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer) return;

            if (!Config.Instance.ToggleVisuals)
                Main.GraveyardVisualIntensity = 0f;
        }
    }
}