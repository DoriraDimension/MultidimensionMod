using MultidimensionMod.Common.Systems;
using MultidimensionMod.Items.Souls;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using MultidimensionMod.Common.Globals;
using MultidimensionMod.Tiles;
using MultidimensionMod.Tiles.Furniture.Stations;

namespace MultidimensionMod.Items.Tools.DevTools
{
    public class SoulMemoryResetter : ModItem
    {
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.rare = ItemRarityID.Green;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.useStyle = ItemUseStyleID.HoldUp;
        }

        public override bool? UseItem(Player player)
        {
            DownedSystem.metAdel = false;
            DownedSystem.metVertrarius = false;
            DownedSystem.listenedToNonsense = false;
            MemorySystem.seenFungusMemory = false;
            MemorySystem.summonedMoonSword = false;
            MemorySystem.obtainedSlimeBelt = false;
            MemorySystem.obtainedSlimeBelt2 = false;

            if (Main.netMode == NetmodeID.Server)
                NetMessage.SendData(MessageID.WorldData);

            return true;
        }
    }
}