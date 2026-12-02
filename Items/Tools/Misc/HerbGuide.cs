using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Tools.Misc
{
    public class HerbGuide : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 32;
            Item.rare = ItemRarityID.Green;
            Item.value = 0;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<MDPlayer>().herbBook = true;
        }
    }
}