using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MultidimensionMod.Base;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Common.Systems;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Placeables.Furniture;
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
	public class PrimeSoul : SoulItem
	{
        public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
			ItemID.Sets.ItemIconPulse[Item.type] = true;
			ItemID.Sets.ItemNoGravity[Item.type] = true;
		}

		public override void SetDefaults()
		{
			Item.width = 28;
			Item.height = 26;
			Item.rare = ModContent.RarityType<PrimeSoulRarity>();
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.shoot = ModContent.ProjectileType<PrimeSoulEffect>();
            Item.shootSpeed = 0f;
            Item.UseSound = SoundID.NPCHit4;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center - new Vector2(0f, 500f), Vector2.Zero, type, 0, 0f, player.whoAmI);
            return false;
        }

        public override bool CanUseItem(Player player)
        {
            if (Synched && !MemorySystem.obtainedMechBrain && player.ownedProjectileCounts[ModContent.ProjectileType<PrimeSoulEffect>()] == 0)
                return true;
            else if (player.ownedProjectileCounts[ModContent.ProjectileType<PrimeSoulEffect>()] > 0 || MemorySystem.obtainedMechBrain)
                return false;
            else
                return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
			if (Synched)
			{
                if (!MemorySystem.obtainedMechBrain)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.Items.PrimeSoul.UseTip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                else if (MemorySystem.obtainedMechBrain)
                {
                    TooltipLine lineTip = new(Mod, "UseItem", Language.GetTextValue("Mods.MultidimensionMod.MiscText.GenericSoulWasUsedTooltip"))
                    {
                        OverrideColor = Color.LightGray
                    };
                    tooltips.Add(lineTip);
                }
                if (Main.keyState.PressingShift())
				{
					TooltipLine line = new(Mod, "Lore", Language.GetTextValue("Mods.MultidimensionMod.Items.PrimeSoul.Lore"))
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
			Texture2D texture = ModContent.Request<Texture2D>("MultidimensionMod/Items/Souls/PrimeSoul").Value;
			spriteBatch.Draw
			(
				texture,
				new Vector2
				(
					Item.position.X - Main.screenPosition.X + Item.width * 0.5f,
					Item.position.Y - Main.screenPosition.Y + Item.height - texture.Height * 0.5f
				),
				new Rectangle(0, 0, texture.Width, texture.Height),
				Color.White,
				rotation,
				texture.Size() * 0.5f,
				scale,
				SpriteEffects.None,
				0f
			);
		}

        public override string InsertDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.PrimeSoulInsert");

        public override string SynchingDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.PrimeSoulRead1");
        public override string SynchingDialogue2 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.PrimeSoulRead2");
        public override string SynchingDialogue3 => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.PrimeSoulRead3");

        public override string SynchingEndDialogue => Language.GetTextValue("Mods.MultidimensionMod.NPCs.Dialogue.Cultissima.PrimeSoulReadDone");
    }

    public class PrimeSoulEffect : ModProjectile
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
                    Item.NewItem(Projectile.GetSource_FromAI(), Projectile.Center, ModContent.ItemType<WarmachineBrain>());
                    for (int m = 0; m < 30; m++)
                    {
                        int dustID = Dust.NewDust(new Vector2(Projectile.Center.X - 1, Projectile.Center.Y - 1), 2, 2, DustID.HallowedWeapons, 0f, 0f, 100, Color.White, 2.5f);
                        Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(6f, 0f), m / (float)30 * 6.28f);
                        Main.dust[dustID].noLight = false;
                        Main.dust[dustID].noGravity = true;
                    }
                }
                MemorySystem.obtainedMechBrain = true;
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

                Dust dust = Dust.NewDustPerfect(spawnPosition, DustID.HallowedWeapons, Vector2.Zero, 0, Color.White, Main.rand.NextFloat(2f, 3f));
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