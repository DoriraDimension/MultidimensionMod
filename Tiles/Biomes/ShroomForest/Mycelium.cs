using MultidimensionMod.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MultidimensionMod.Tiles.Biomes.ShroomForest
{
    public class Mycelium : ModTile
	{
		public override void SetStaticDefaults()
		{
            Main.tileBlendAll[Type] = true;
            Main.tileBrick[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.Grass[Type] = true;
            TileID.Sets.Conversion.Grass[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            //TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true; // Would allow the tile to stay even when surrounded by solid tiles.
            DustType = ModContent.DustType<MushroomDust>();
            AddMapEntry(new Color(299, 35, 24));
        }

        public override void RandomUpdate(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            Tile up = Main.tile[i, j - 1];
            Tile up2 = Main.tile[i, j - 2];
            Tile upRight = Main.tile[i + 1, j - 1];
            Tile upRight2 = Main.tile[i + 1, j - 2];
            int grassType = tile.TileType;
            TileColorCache tileColor = tile.BlockColorAndCoating();
            bool grassHasSpread = false;
            for (int i2 = i - 1; i2 <= i + 1; i2++)
            {
                for (int j2 = j - 1; j2 <= j + 1; j2++)
                {
                    Tile neighbor = Main.tile[i2, j2];
                    if (i == i2 && j == j2 || !neighbor.HasTile)
                    {
                        continue;
                    }
                    if (neighbor.TileType == TileID.Dirt)
                    {
                        WorldGen.SpreadGrass(i2, j2, TileID.Dirt, grassType, repeat: false, tileColor);
                        if (neighbor.TileType == grassType)
                        {
                            WorldGen.SquareTileFrame(i2, j2);
                            grassHasSpread = true;
                        }
                    }
                }
            }
            if (WorldGen.genRand.NextBool(60) && !up.HasTile && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<Mushroom>(), mute: true, style: Main.rand.Next(5));
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<Mushroom>(), Main.rand.Next(5), 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (WorldGen.genRand.NextBool(60)&& !up.HasTile && up.LiquidType == LiquidID.Water)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<MushroomReed>(), mute: true);
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<MushroomReed>(),0, 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (WorldGen.genRand.NextBool(120) && !up.HasTile && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<TallMushroom>(), mute: true, style: Main.rand.Next(5));
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<TallMushroom>(), Main.rand.Next(5), 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (WorldGen.genRand.NextBool(5000) && !up.HasTile && !up2.HasTile && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<YoungMushroom>(), mute: true, style: Main.rand.Next(3));
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<YoungMushroom>(), Main.rand.Next(5), 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (WorldGen.genRand.NextBool(2500) && !up.HasTile && !up2.HasTile && !upRight.HasTile && !upRight2.HasTile && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<KingsCapPlaced>(), mute: true);
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<KingsCapPlaced>(), Main.rand.Next(5), 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (Main.netMode == NetmodeID.Server && grassHasSpread)
            {
                NetMessage.SendTileSquare(-1, i, j, 3);
            }
        }

        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                fail = true;
                Framing.GetTileSafely(i, j).TileType = TileID.Dirt;
            }
        }

        public static bool PlaceObject(int x, int y, int type, bool mute = false, int style = 0, int random = -1, int direction = -1)
        {
            if (!TileObject.CanPlace(x, y, type, style, direction, out TileObject toBePlaced, false))
            {
                return false;
            }
            toBePlaced.random = random;
            if (TileObject.Place(toBePlaced) && !mute)
            {
                WorldGen.SquareTileFrame(x, y, true);
            }
            return false;
        }
    }
}