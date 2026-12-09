using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MultidimensionMod.Base;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Common.Systems;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Weapons.Ranged.Others;
using MultidimensionMod.Projectiles.Ranged;
using MultidimensionMod.Rarities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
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
            Item.shoot = ModContent.ProjectileType<GolemSoulEffect>();
            Item.shootSpeed = 0f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, player.Center - new Vector2(0f, 2000f), Vector2.Zero, type, 0, 0f, player.whoAmI);
            return false;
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
            if (Synched && !MemorySystem.obtainedBrick && player.ownedProjectileCounts[ModContent.ProjectileType<GolemSoulEffect>()] == 0)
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
        public int AdvanceSummoning = 0;
        private Vector2 StartPosition;
        private Vector2 TargetPosition;

        private const int TravelDuration = 75;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 118;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 360;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];

            StartPosition = Projectile.Center;
            TargetPosition = player.Center - new Vector2(0f, 160f);
        }
        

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
            float progress = MathHelper.Clamp(AdvanceSummoning / (float)TravelDuration, 0f, 1f);
            if (AdvanceSummoning >= 60)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    modPlayer.SetCameraFocus(TargetPosition);
                }
            }
            if (AdvanceSummoning == 240)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.frame = 1;
                    SoundEngine.PlaySound(SoundID.NPCHit41);
                    Item.NewItem(Projectile.GetSource_FromAI(), Projectile.Center, ModContent.ItemType<SunrayBrick>());
                }
                MemorySystem.obtainedBrick = true;
            }
            if (Projectile.timeLeft == 10)
            {
                for (int i = 0; i < 20; i++)
                {
                    Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.Find<ModGore>("MultidimensionMod/GolemSoulGore").Type, Main.rand.Next(1, 2));
                }
                SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/TheExplosion"), Projectile.position);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center.X, Projectile.Center.Y, 0f, 0f, ModContent.ProjectileType<HeDiesNow>(), 0, 0, Main.myPlayer); //He dies now
            }
            if (AdvanceSummoning <= TravelDuration)
            {
                //Smoothly accelerate and decelerate.
                float easedProgress = progress * progress * (3f - 2f * progress);

                Projectile.Center = Vector2.Lerp(StartPosition, TargetPosition, easedProgress);
            }
            else
            {
                Projectile.Center = TargetPosition;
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

    internal class HeDiesNow : ModProjectile
    {
        public override string Texture => "MultidimensionMod/Projectiles/Ranged/CompletelyOutOfPlaceExplosionGif";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 14;
        }

        public override void SetDefaults()
        {
            Projectile.width = 150;
            Projectile.height = 150;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 70)
                Projectile.timeLeft = 70;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 14)
                {
                    Projectile.frame = 0;
                }
            }
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            var effects = Projectile.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            int height = texture.Height / 14;
            int y = height * Projectile.frame;
            Rectangle rect = new(0, y, texture.Width, height);
            Vector2 drawOrigin = new(texture.Width / 2, Projectile.height / 2);

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, new Rectangle?(rect), Color.White, Projectile.rotation, drawOrigin, Projectile.scale, effects, 0);
            return false;
        }
    }
}