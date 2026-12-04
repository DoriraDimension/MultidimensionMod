using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using MultidimensionMod.Common.Players;

namespace MultidimensionMod.Items.Accessories
{
    //[AutoloadEquip(EquipType.Waist)]
    public class FirstAssassinBelt : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 30;
            Item.accessory = true;
            Item.value = Item.sellPrice(0, 0, 50, 0);
            Item.rare = ItemRarityID.Yellow;
            Item.defense = 3;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.jumpSpeedBoost += 0.50f;
            Player.jumpHeight += 10;
            player.moveSpeed += 0.05f;
            if (player.velocity.Y != 0f)
            {
                player.moveSpeed += 0.05f;
            }
            player.GetModPlayer<MDPlayer>().AngelBelt = true;
            player.blackBelt = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ModContent.ItemType<RoyalBelt>())
            .AddIngredient(ModContent.ItemType<QueenBelt>())
            .AddIngredient(ItemID.BlackBelt)
            .AddTile(TileID.TinkerersWorkbench)
            .Register();
        }
    }
}