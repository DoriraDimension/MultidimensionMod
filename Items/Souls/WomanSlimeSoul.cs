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
	public class WomanSlimeSoul : SoulItem
	{
        public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
			Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(7, 7));
			ItemID.Sets.AnimatesAsSoul[Item.type] = true;
			ItemID.Sets.ItemIconPulse[Item.type] = true;
			ItemID.Sets.ItemNoGravity[Item.type] = true;
		}

		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 48;
			Item.rare = ModContent.RarityType<WomanSlimeSoulRarity>();
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.shoot = ModContent.ProjectileType<QueenSlimeSoulEffect>();
            Item.shootSpeed = 0f;
            Item.UseSound = SoundID.Item155;
        }
        public override bool CanUseItem(Player player)
        {
            if (Synched && !MemorySystem.obtainedSlimeBelt2 && player.ownedProjectileCounts[ModContent.ProjectileType<QueenSlimeSoulEffect>()] == 0)
                return true;
            else if (player.ownedProjectileCounts[ModContent.ProjectileType<QueenSlimeSoulEffect>()] > 0 || MemorySystem.obtainedSlimeBelt2)
                return false;
            else
                return false;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center - new Vector2(0f, 500f), Vector2.Zero, type, 0, 0f, player.whoAmI);
            return false;
        }


        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Synched)
            {
                if (!MemorySystem.obtainedSlimeBelt2)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.Items.KingSlimeSoul.UseTip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                else if (MemorySystem.obtainedSlimeBelt2)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.MiscText.GenericSoulWasUsedTooltip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                if (Main.keyState.PressingShift())
                {
                    TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.MultidimensionMod.Items.WomanSlimeSoul.Lore"))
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

        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D texture = ModContent.Request<Texture2D>("MultidimensionMod/Items/Souls/WomanSlimeSoul").Value;
            Rectangle frame;
            frame = Main.itemAnimations[Item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]);
            Vector2 origin = frame.Size() / 2f;
            spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, Color.White, rotation, origin, scale, SpriteEffects.None, 0f);
        }

        public override string InsertDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.QueenSlimeSoulInsert");

        public override string SynchingDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.QueenSlimeSoulRead1");
        public override string SynchingDialogue2 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.QueenSlimeSoulRead2");
        public override string SynchingDialogue3 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.QueenSlimeSoulRead3");

        public override string SynchingEndDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.QueenSlimeSoulReadDone");
    }

    public class QueenSlimeSoulEffect : ModProjectile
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
                PullDust(progress);
                UpdatePulledDust(progress);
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
                    for (int m = 0; m < 30; m++)
                    {
                        int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.PinkSlime, 0f, 0f, 100, Color.White, 2.5f);
                        Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(6f, 0f), m / (float)30 * 6.28f);
                        Main.dust[dustID].noLight = false;
                        Main.dust[dustID].noGravity = true;
                    }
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

        private void PullDust(float progress)
        {
            // Spawn a few particles every 4 ticks.
            if (AdvanceSummoning % 4 != 0)
                return;

            for (int i = 0; i < 3; i++)
            {
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                float distance = Main.rand.NextFloat(100f, 300f);

                Vector2 spawnPosition = Projectile.Center + angle.ToRotationVector2() * distance;

                Dust dust = Dust.NewDustPerfect(spawnPosition, DustID.PinkSlime, Vector2.Zero, 0, Color.White, Main.rand.NextFloat(2f, 3f));
                dust.scale = 2f * progress;
                dust.noGravity = true;
                dust.customData = this;
            }
        }

        private void UpdatePulledDust(float progress)
        {
            float attractionSpeed = MathHelper.Lerp(1f, 12f, progress);

            foreach (Dust dust in Main.dust)
            {
                if (!dust.active || dust.customData != this)
                    continue;

                Vector2 direction = Projectile.Center - dust.position;
                float distance = direction.Length();

                if (distance < 12f)
                {
                    dust.active = false;
                    dust.customData = null;
                    continue;
                }

                direction.Normalize();

                dust.velocity = direction * attractionSpeed;
                dust.noGravity = true;
            }
        }
    }
}