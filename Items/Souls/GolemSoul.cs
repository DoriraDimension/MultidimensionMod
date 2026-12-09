using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MultidimensionMod.Base;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Common.Systems;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace MultidimensionMod.Items.Souls
{
	public class GolemSoul : SoulItem
	{
        public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
			Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(7, 8));
			ItemID.Sets.AnimatesAsSoul[Item.type] = true;
			ItemID.Sets.ItemIconPulse[Item.type] = true;
			ItemID.Sets.ItemNoGravity[Item.type] = true;
		}

		public override void SetDefaults()
		{
			Item.width = 66;
			Item.height = 66;
			Item.rare = ModContent.RarityType<GolemSoulRarity>();
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            //Item.shoot = ModContent.ProjectileType<GolemSoulEffect>();
            Item.shootSpeed = 0f;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Synched)
            {
                if (!MemorySystem.obtainedBrick)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.Items.GolemSoul.UseTip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                else if (MemorySystem.obtainedSlimeBelt)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.MiscText.GenericSoulWasUsedTooltip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                if (Main.keyState.PressingShift())
                {
                    TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.MultidimensionMod.Items.GolemSoul.Lore"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(line);
                }
                else
                {
                    TooltipLine line = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Viewer"))
                    {
                        OverrideColor = Color.Gray,
                    };
                    tooltips.Add(line);
                }
            }
        }

        public override bool CanUseItem(Player player)
        {
            if (Synched && !MemorySystem.obtainedBrick)
                return true;
            else if (player.ownedProjectileCounts[ModContent.ProjectileType<GolemSoulEffect>()] > 0 || MemorySystem.obtainedBrick)
                return false;
            else
                return false;
        }

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D texture = ModContent.Request<Texture2D>("MultidimensionMod/Items/Souls/GolemSoul").Value;
            Rectangle frame;
            frame = Main.itemAnimations[Item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]);
            Vector2 origin = frame.Size() / 2f;
            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, Color.White, rotation, origin, scale, SpriteEffects.None, 0f);
        }

        public override string InsertDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.GolemSoulInsert");

        public override string SynchingDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.GolemSoulRead1");
        public override string SynchingDialogue2 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.GolemSoulRead2");
        public override string SynchingDialogue3 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.GolemSoulRead3");

        public override string SynchingEndDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.GolemSoulReadDone");
    }

    public class GolemSoulEffect : ModProjectile
    {
        public override string Texture => "MultidimensionMod/Projectiles/NoTexture";

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 660;
        }

        public int AdvanceSummoning = 0;
        public float ShakeStrength = 0f;
        public float ShakeFrames = 0f;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            MDPlayer modPlayer = player.GetModPlayer<MDPlayer>();
            AdvanceSummoning++;
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }
            float progress = MathHelper.Clamp(AdvanceSummoning / 300f, 0.5f, 1f);
            if (AdvanceSummoning < 600)
            {

            }
            if (AdvanceSummoning >= 60 && AdvanceSummoning < 660)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    modPlayer.SetCameraFocus(Projectile.Center);
                }
            }
            if (AdvanceSummoning >= 60 && AdvanceSummoning < 600)
            {
                if (!ModContent.GetInstance<MDConfig>().ScreenshakeDisable)
                {
                    float shakeIntensity = MathHelper.Lerp(0f, 5f, progress);

                    modPlayer.StartScreenShake(shakeIntensity, 2);
                }
                if (Main.myPlayer == Projectile.owner)
                {
                    modPlayer.SetCameraFocus(Projectile.Center);
                }
            }

            if (AdvanceSummoning == 599)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath64);
                    Item.NewItem(Projectile.GetSource_FromAI(), Projectile.Center, ModContent.ItemType<QueenBelt>());
                }
                MemorySystem.obtainedSlimeBelt2 = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            MDPlayer modPlayer = player.GetModPlayer<MDPlayer>();
            if (Main.myPlayer == Projectile.owner)
            {
                modPlayer.ResetCameraFocus();
            }
        }
    }
}