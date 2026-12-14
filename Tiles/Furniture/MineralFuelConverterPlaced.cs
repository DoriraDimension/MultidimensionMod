using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MultidimensionMod.Dusts;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Items.Placeables;
using MultidimensionMod.Items.Placeables.Biomes.ShroomForest;
using MultidimensionMod.Items.Placeables.Furniture;
using MultidimensionMod.Items.Placeables.Furniture.RedMush;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace MultidimensionMod.Tiles.Furniture
{
    public class MineralFuelConverterPlaced : ModTile
    {
        public int CurrentDimensium;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Origin = new Point16(2, 3);
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 18 };
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileObjectData.addTile(Type);
            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(47, 54, 88), name);
            DustType = ModContent.DustType<DimensionDust1>();
        }

        public override bool RightClick(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (player.FindItem(ModContent.ItemType<Dimensium>()) > 0)
            {
                SoundEngine.PlaySound(SoundID.Grab, player.position);
            }
            foreach (Item item in player.inventory)
            {
                if (item.type == ModContent.ItemType<Dimensium>())
                {
                    player.ConsumeItem(ModContent.ItemType<Dimensium>());
                    CurrentDimensium++;
                }
            }
            if (CurrentDimensium >= 3)
            {
                SoundEngine.PlaySound(SoundID.Zombie48 with { Volume = 1.50f }, player.position);
                Item.NewItem(player.GetSource_TileInteraction(i, j), new Vector2(i * 16, j * 16), ModContent.ItemType<Dimensium2>());
                CurrentDimensium = 0;
            }
            return true;
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<MineralFuelConverter>());
            yield return new Item(ModContent.ItemType<Dimensium>(), CurrentDimensium);
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<Dimensium>();
        }
    }
}