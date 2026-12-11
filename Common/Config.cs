using System.ComponentModel;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace ToggleGraveyardVisualsAndMusic.Common
{
    public class Config : ModConfig
    {
        public static Config Instance;
        public override void OnLoaded() { Instance = this; }

        public override ConfigScope Mode => ConfigScope.ClientSide;

        // =======================================================================================

        [DefaultValue(false)]
        public bool ToggleVisuals;
        [DefaultValue(false)]
        public bool ToggleMusic;
    }
}