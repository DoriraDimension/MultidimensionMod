using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MultidimensionMod.Tiles.Biomes;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace MultidimensionMod.Common.Systems
{
    public class ShaleLayerGen : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name.Equals("Shinies"));

            if (index != -1)
            {
                tasks.Insert(index + 1, new PassLegacy("MultidimensionMod: Shale", GenerateShale));
                tasks.Insert(index + 2,  new PassLegacy("MultidimensionMod: Smoldering Shaleplate", GenerateSmolderingShaleplate));
            }
        }

        private void GenerateShale(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Tempering the lower world";

            float rockLayer = (float)GenVars.rockLayerLow;
            float underworldTop = Main.maxTilesY - 150f;

            // Position where the predominantly solid Shale layer begins.
            float shaleLayerTop = MathHelper.Lerp(rockLayer, underworldTop, 0.65f);

            // Height of the transition above the main Shale layer.
            float transitionHeight = (underworldTop - rockLayer) * 0.08f;

            float transitionTop = shaleLayerTop - transitionHeight;

            int shaleType = ModContent.TileType<ShalestonePlaced>();

            int generationStart = (int)transitionTop;

            for (int x = 0; x < Main.maxTilesX; x++)
            {
                for (int y = generationStart; y < underworldTop; y++)
                {
                    Tile tile = Main.tile[x, y];

                    // Only replace ordinary Stone.
                    if (!tile.HasTile || tile.TileType != TileID.Stone)
                        continue;

                    float depthProgress = MathHelper.Clamp((y - transitionTop) / transitionHeight, 0f, 1f);

                    // Smoothly increase the replacement probability.
                    float shaleChance = MathHelper.Lerp(0f, 1f, MathHelper.SmoothStep(0f, 1f, depthProgress)
                    );

                    if (WorldGen.genRand.NextFloat() < shaleChance)
                    {
                        tile.TileType = (ushort)shaleType;
                    }
                }
            }
        }

        private void GenerateSmolderingShaleplate(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Tempering the lower world further";

            int shaleType = ModContent.TileType<ShalestonePlaced>();
            int shaleplateType = ModContent.TileType<SmolderingShaleplatePlaced>();

            float rockLayer = (float)GenVars.rockLayerLow;
            float underworldTop = Main.maxTilesY - 200f;

            float shaleLayerTop = MathHelper.Lerp(rockLayer, underworldTop, 0.65f);

            int minY = (int)shaleLayerTop;

            for (int x = 0; x < Main.maxTilesX; x++)
            {
                for (int y = minY; y < underworldTop; y++)
                {
                    Tile tile = Main.tile[x, y];

                    if (!tile.HasTile || tile.TileType != shaleType)
                        continue;

                    // Increase deposit frequency deeper into the Shale layer.
                    float depthProgress = MathHelper.Clamp((y - shaleLayerTop) / (underworldTop - shaleLayerTop), 0f, 1f);

                    float spawnChance = MathHelper.Lerp(0.002f, 0.012f, depthProgress);

                    if (WorldGen.genRand.NextFloat() >= spawnChance)
                        continue;

                    // Generate a small vein.
                    int veinSize = WorldGen.genRand.Next(3, 8);

                    WorldGen.TileRunner(x, y, veinSize, WorldGen.genRand.Next(2, 4), shaleplateType, false, 0f, 0f, false, true);
                }
            }
        }
    }
}