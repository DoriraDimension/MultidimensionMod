using MultidimensionMod.Items.Materials;
using MultidimensionMod.Tiles.Furniture.Stations;
using MultidimensionMod.Tiles.Furniture.VoidMatter;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Weapons.Melee.Swords
{
	public class DarkMatterImpacter : ModItem
	{
		public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
		}

		public override void SetDefaults()
		{
			Item.damage = 61;
			Item.DamageType = DamageClass.Melee;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.width = 62;
			Item.height = 86;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.knockBack = 14;
			Item.value = Item.sellPrice(0, 0, 56, 0);
			Item.rare = ItemRarityID.Orange;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
			.AddIngredient(ModContent.ItemType<DarkMatterClump>(), 14)
            .AddIngredient(ModContent.ItemType<Dimensium>(), 5)
            .AddCondition(Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DarkMatterDriveCondition"), () => RememberAnalysis.AnalysedDarkMatterDrive && DimensionalForgeTileEntity.HasDarkMatterDrive()).AddTile(ModContent.TileType<DimensionalForge>())
            .Register();
		}
	}
}