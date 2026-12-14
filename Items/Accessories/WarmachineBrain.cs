using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Rarities;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Accessories
{
    public class WarmachineBrain : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 40;
            Item.accessory = true;
            Item.value = Item.sellPrice(0, 0, 60, 0);
            Item.rare = ModContent.RarityType<AseGneblessaArtifact>();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
            player.manaCost -= 0.10f;
            player.maxTurrets += 1;
            player.GetModPlayer<MDPlayer>().WarBrain = true;
        }
    }
}