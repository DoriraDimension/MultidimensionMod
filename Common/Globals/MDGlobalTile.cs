using MultidimensionMod.Common.Players;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Items.Potions.Food;
using MultidimensionMod.Items.Weapons.Typeless;
using MultidimensionMod.Tiles;
using MultidimensionMod.Tiles.Biomes;
using MultidimensionMod.Tiles.Biomes.FrozenUnderworld;
using MultidimensionMod.Tiles.Biomes.ShroomForest;
using MultidimensionMod.Tiles.Ores;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace MultidimensionMod.Common.Globals
{
    public class MDGlobalTile : GlobalTile
    {
        public static ushort[] PlantTypes;
        private int FumeSpiralTile;
        private int ShalestoneTile;

        public override void SetStaticDefaults()
        {
            Main.tileMerge[TileID.Ash][TileID.Hellstone] = true;
            FumeSpiralTile = ModContent.TileType<FumeSpiral>();
            ShalestoneTile = ModContent.TileType<ShalestonePlaced>();
        }

        public override void RandomUpdate(int i, int j, int type)
        {
            Tile tile = Main.tile[i, j];
            if (tile.HasUnactuatedTile)
            {
                if (type == TileID.Grass || type == TileID.JungleGrass || type == TileID.CorruptGrass || type == TileID.CorruptJungleGrass || type == TileID.CrimsonGrass || type == TileID.CrimsonJungleGrass || type == TileID.MushroomGrass || type == ModContent.TileType<Mycelium>() || type == TileID.HallowedGrass)
                {
                    if (MDWorld.MadnessMoon)
                    {
                        if (Main.rand.NextBool(1500))
                        {
                            WorldGen.PlaceTile(i, j - 1, ModContent.TileType<MadnessShroomPlaced>(), mute: true);
                        }
                    }
                }
                if (type == TileID.Stone)
                {
                    int attachDirection = Main.rand.Next(4);
                    for (int k = 0; k < 4; k++)
                    {
                        int direction = (attachDirection + k) % 4;

                        int iridulX = i;
                        int iridulY = j;

                        switch (direction)
                        {
                            case 0: // Above
                                iridulY--;
                                break;

                            case 1: // Below
                                iridulY++;
                                break;

                            case 2: // Left
                                iridulX--;
                                break;

                            case 3: // Right
                                iridulX++;
                                break;
                        }
                        if (IsNearShimmer(i, j, 30) && WorldGen.InWorld(iridulX, iridulY) && !Main.tile[iridulX, iridulY].HasTile && (!Main.tile[i - 1, j].HasTile && !Main.tile[i - 1, j].LeftSlope
                            || !Main.tile[i + 1, j].HasTile && !Main.tile[i - 1, j].RightSlope || !Main.tile[i, j - 1].HasTile && !Main.tile[i - 1, j].TopSlope || !Main.tile[i, j + 1].HasTile && !Main.tile[i - 1, j].BottomSlope))
                        {
                            if (Main.rand.NextBool(1000))
                            {
                                WorldGen.PlaceTile(iridulX, iridulY, ModContent.TileType<IridulPlaced>(), mute: true);
                            }
                        }
                    }
                }
                if ((tile.TileType == FumeSpiralTile || tile.TileType == ShalestoneTile) && WorldGen.GrowMoreVines(i, j))
                {
                    int growChance = 70;
                    if (tile.TileType == FumeSpiralTile)
                    {
                        growChance = 7;
                    }

                    int below = j + 1;
                    Tile tileBelow = Main.tile[i, below];
                    if (WorldGen.genRand.NextBool(growChance) && !tileBelow.HasTile && tileBelow.LiquidType != LiquidID.Lava)
                    {
                        bool vineIsHangingOffValidTile = false;
                        for (int above = j; above > j - 10; above--)
                        {
                            Tile tileAbove = Main.tile[i, above];
                            if (tileAbove.BottomSlope)
                            {
                                return;
                            }

                            if (tileAbove.HasTile && tileAbove.TileType == ShalestoneTile && !tileAbove.BottomSlope)
                            {
                                vineIsHangingOffValidTile = true;
                                break;
                            }
                        }

                        if (vineIsHangingOffValidTile)
                        {
                            tileBelow.TileType = (ushort)FumeSpiralTile;
                            tileBelow.HasTile = true;
                            tileBelow.CopyPaintAndCoating(tile);
                            WorldGen.SquareTileFrame(i, below);
                            if (Main.netMode == NetmodeID.Server)
                            {
                                NetMessage.SendTileSquare(-1, i, below);
                            }
                        }
                    }
                }
            }
        }

        public override bool ShakeTree(int x, int y, TreeTypes treeType)
        {
            if (treeType == TreeTypes.Mushroom && Main.rand.NextBool(120))
            {
                if (Main.rand.NextBool(2))
                {
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ModContent.ItemType<SparklyHoneydew>());
                    return true;
                }
                else
                {
                    Item.NewItem(new EntitySource_ShakeTree(x, y), x * 16, y * 16, 16, 16, ModContent.ItemType<BlackPersimmon>());
                    return true;
                }
            }
            return false;
        }

        public override void Drop(int i, int j, int type)
        {
            if (type == TileID.Larva)
            {
                if (Main.rand.NextBool(3))
                {
                    Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<HiveNugget>());
                }
            }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (TileID.Sets.Conversion.Stone[type] && !MDSets.Tiles.EbonBlocks[type] && !MDSets.Tiles.CrimBlocks[type] && !MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<Geode>(), 1, false, 0, false, false);
                }
            }
            else
                if (TileID.Sets.Conversion.Stone[type] && !MDSets.Tiles.EbonBlocks[type] && !MDSets.Tiles.CrimBlocks[type] && !MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<Geode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes && Main.hardMode)
            {
                if (TileID.Sets.Conversion.Stone[type] && !MDSets.Tiles.EbonBlocks[type] && !MDSets.Tiles.CrimBlocks[type] && !MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<OmniGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (TileID.Sets.Conversion.Stone[type] && !MDSets.Tiles.EbonBlocks[type] && !MDSets.Tiles.CrimBlocks[type] && !MDSets.Tiles.HallowBlocks[type] && !MDSets.Tiles.EbonBlocks[type] && !MDSets.Tiles.CrimBlocks[type] && !MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(200) && Main.hardMode)
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<OmniGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (TileID.Sets.Conversion.Ice[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<FrozenGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (TileID.Sets.Conversion.Ice[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<FrozenGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (TileID.Sets.Conversion.Sandstone[type] && Main.rand.NextBool(100) || TileID.Sets.Conversion.HardenedSand[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<SandstoneGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (TileID.Sets.Conversion.Sandstone[type] && Main.rand.NextBool(200) || TileID.Sets.Conversion.HardenedSand[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<SandstoneGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (MDSets.Tiles.EbonBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<DecayGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (MDSets.Tiles.EbonBlocks[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<DecayGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (MDSets.Tiles.CrimBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<BloodGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (MDSets.Tiles.CrimBlocks[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<BloodGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes && Main.hardMode)
            {
                if (MDSets.Tiles.JungleBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<MuddyGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (MDSets.Tiles.JungleBlocks[type] && Main.rand.NextBool(200) && Main.hardMode)
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<MuddyGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (MDSets.Tiles.HellBlocks[type] && Main.rand.NextBool(100))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<MagmaGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (MDSets.Tiles.HellBlocks[type] && Main.rand.NextBool(200))
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<MagmaGeode>(), 1, false, 0, false, false);
                }
            if (Main.player[Main.myPlayer].GetModPlayer<MDPlayer>().Geodes)
            {
                if (MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(100) && Main.hardMode)
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<FairyGeode>(), 1, false, 0, false, false);
                }
            }
            else
                if (MDSets.Tiles.HallowBlocks[type] && Main.rand.NextBool(200) && Main.hardMode)
                {
                    Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<FairyGeode>(), 1, false, 0, false, false);
                }
            return;
        }

        private bool IsNearShimmer(int i, int j, int range)
        {
            for (int x = -range; x <= range; x++)
            {
                for (int y = -range; y <= range; y++)
                {
                    int checkX = i + x;
                    int checkY = j + y;

                    if (!WorldGen.InWorld(checkX, checkY))
                        continue;

                    Tile tile = Main.tile[checkX, checkY];

                    if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Shimmer)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}