using MultidimensionMod.Tiles.Biomes.ShroomForest;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using MultidimensionMod.Tiles.Biomes;

namespace MultidimensionMod.Items.Placeables.Biomes
{
    public class Shalestone : ModItem
    {
        public override void SetStaticDefaults()
        {
        }

        public override void SetDefaults()
        {

            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ItemRarityID.White;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<ShalestonePlaced>();
        }
    }
}