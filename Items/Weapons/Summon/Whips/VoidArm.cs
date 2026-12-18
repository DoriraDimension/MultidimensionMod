using MultidimensionMod.Buffs.Minions;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Projectiles.Summon.Whips;
using MultidimensionMod.Tiles.Furniture.Stations;
using MultidimensionMod.Tiles.Furniture.VoidMatter;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Weapons.Summon.Whips
{
	public class VoidArm : ModItem
	{
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(VoidArmWhipTag.TagDamage);
        public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
		}

		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 42;
			Item.useTime = 40;
			Item.useAnimation = 40;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.value = Item.sellPrice(0, 0, 70, 0);
			Item.rare = ItemRarityID.Orange;
			Item.DefaultToWhip(ModContent.ProjectileType<VoidArmProj>(), 22, 6, 7);

		}

		public override void AddRecipes()
		{
			CreateRecipe()
		    .AddIngredient(ModContent.ItemType<DarkMatterClump>(), 10)
            .AddIngredient(ModContent.ItemType<Dimensium>(), 5)
            .AddCondition(Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DarkMatterDriveCondition"), () => RememberAnalysis.AnalysedDarkMatterDrive && DimensionalForgeTileEntity.HasDarkMatterDrive())
            .AddTile(ModContent.TileType<DimensionalForge>())
            .Register();
		}

		public override bool MeleePrefix()
		{
			return true;
		}
	}
}