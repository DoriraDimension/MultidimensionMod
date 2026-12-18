using Microsoft.Xna.Framework;
using MultidimensionMod.Buffs.Minions;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Projectiles.Summon.Minions;
using MultidimensionMod.Tiles.Furniture.Stations;
using MultidimensionMod.Tiles.Furniture.VoidMatter;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Weapons.Summon.Minions
{
	public class DarkRebels : ModItem
	{
		public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
			ItemID.Sets.GamepadWholeScreenUseRange[Item.type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Item.type] = true;
		}

		public override void SetDefaults()
		{
			Item.damage = 22;
			Item.DamageType = DamageClass.Summon;
			Item.knockBack = 1f;
			Item.mana = 10;
			Item.width = 40;
			Item.height = 38;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.value = Item.sellPrice(0, 0, 80, 0);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.NPCHit54;
			Item.noMelee = true;
			Item.buffType = ModContent.BuffType<DarkRebelsBuff>();
			Item.shoot = ModContent.ProjectileType<DarkRebelsMinion>();
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			player.AddBuff(Item.buffType, 2);
			var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
			projectile.originalDamage = Item.damage;
			return false;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
		{
			position = Main.MouseWorld;
		}

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<PaleMatter>(), 5)
                .AddIngredient(ModContent.ItemType<Dimensium>(), 3)
            .AddCondition(Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DarkMatterDriveCondition"), () => RememberAnalysis.AnalysedDarkMatterDrive && DimensionalForgeTileEntity.HasDarkMatterDrive())
            .AddTile(ModContent.TileType<DimensionalForge>())
                .Register();
        }
    }
}