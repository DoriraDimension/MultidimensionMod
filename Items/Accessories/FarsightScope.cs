using MultidimensionMod.Items.Materials;
using MultidimensionMod.Common.Players;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using System.Collections.Generic;
using Terraria.Localization;

namespace MultidimensionMod.Items.Accessories
{
    public class FarsightScope : ModItem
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
            Item.rare = ItemRarityID.Cyan;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<MDPlayer>().FarLens = true;
            player.aggro -= 400;
            player.GetDamage(DamageClass.Ranged) += 0.10f;
            player.GetCritChance(DamageClass.Ranged) += 0.10f;
            if (player.inventory[player.selectedItem].useAmmo == AmmoID.Bullet || player.inventory[player.selectedItem].useAmmo == AmmoID.Gel || player.inventory[player.selectedItem].useAmmo == AmmoID.CandyCorn || player.inventory[player.selectedItem].useAmmo == AmmoID.Stake)
            {
                player.scope = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.ReconScope)
            .AddIngredient(ModContent.ItemType<FarsightLens>())
            .AddIngredient(ItemID.FragmentVortex, 6)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
        }
    }
}