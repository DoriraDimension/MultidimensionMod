using MultidimensionMod.Items.Weapons.Melee.Boomerangs;
using MultidimensionMod.Items.Weapons.Ranged.Bows;
using MultidimensionMod.Items.Vanity;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Pets;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Items.Potions.Food;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Creative;
using System;
using MultidimensionMod.Items.Vanity.Masks;

namespace MultidimensionMod.Items.Bags
{
    public class MonarchBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 3;
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.consumable = true;
            Item.width = 42;
            Item.height = 40;
            Item.rare = ItemRarityID.Blue;
            Item.expert = true;
        }

        public override bool CanRightClick()
        {
            return true;
        }

        public override void ModifyItemLoot(ItemLoot Itemloot)
        {
            Itemloot.Add(ItemDropRule.Common(ModContent.ItemType<MonarchMask>(), 7));
            Itemloot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Musharang>(), ModContent.ItemType<Mushbow>()));
            Itemloot.Add(ItemDropRule.Common(ModContent.ItemType<HeartyTruffle>()));
            Itemloot.Add(ItemDropRule.Common(ModContent.ItemType<Mushmatter>(), 1, 5, 10));
            Itemloot.Add(ItemDropRule.Common(ModContent.ItemType<MushiumBar>(), 3, 1, 2));
            Itemloot.Add(ItemDropRule.Common(ModContent.ItemType<SusSporeBag>(), 10));
        }
    }
}