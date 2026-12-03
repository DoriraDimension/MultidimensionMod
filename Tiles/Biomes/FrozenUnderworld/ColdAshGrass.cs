using Microsoft.Xna.Framework;
using MultidimensionMod.Tiles.Biomes.ShroomForest;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MultidimensionMod.Tiles.Biomes.FrozenUnderworld
{
    public class ColdAshGrass : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileMerge[Type][TileID.AshGrass] = true;
            Main.tileBrick[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.Grass[Type] = true;
            TileID.Sets.Conversion.Grass[Type] = true;
            TileID.Sets.CanBeDugByShovel[Type] = true;
            TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = false;
            TileID.Sets.DoesntPlaceWithTileReplacement[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            Main.tileMerge[Type][ModContent.TileType<ColdAsh>()] = true;
            Main.tileMerge[Type][TileID.Ash] = true;
            Main.tileMerge[ModContent.TileType<ColdAsh>()][Type] = true;
            TileID.Sets.NeedsGrassFraming[Type] = true;
            TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<ColdAsh>();
            AddMapEntry(new Color(60, 99, 181));
            MinPick = 10;
            MineResist = 0.1f;
            DustType = DustID.Snow;
            HitSound = SoundID.Dig;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
            => num = fail ? 1 : 3;


        public override void FloorVisuals(Player player)
        {
            if (player.velocity.X != 0f && Main.rand.NextBool(20))
            {
                Dust dust = Dust.NewDustDirect(player.Bottom, 0, 0, DustType, 0f, -Main.rand.NextFloat(2f));
                dust.noGravity = true;
                dust.fadeIn = 1f;
            }
        }

        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (!fail)
            {
                fail = true;
                Framing.GetTileSafely(i, j).TileType = (ushort)ModContent.TileType<ColdAsh>();
            }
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
            if (WorldGen.genRand.NextBool(3000) && !up.HasTile && !tile.LeftSlope && !tile.RightSlope && !tile.IsHalfBlock)
            {
                WorldGen.PlaceTile(i, j - 1, ModContent.TileType<Mushroom>(), mute: true, style: 0);
                NetMessage.SendObjectPlacement(-1, i, j - 1, ModContent.TileType<Iceblossom>(), 0, 0, -1, -1);
                if (up.HasTile)
                    up.CopyPaintAndCoating(tile);
            }
            if (Main.netMode == NetmodeID.Server && grassHasSpread)
            {
                NetMessage.SendTileSquare(-1, i, j, 3);
            }
        }
    }
}
