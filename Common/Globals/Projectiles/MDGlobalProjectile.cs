using System;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using MultidimensionMod.Base;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Weapons.Typeless;
using MultidimensionMod.NPCs.TownNPCs;
using MultidimensionMod.Projectiles.Magic;
using MultidimensionMod.Projectiles.Ranged;
using MultidimensionMod.Tiles.Biomes.FrozenUnderworld;
using MultidimensionMod.Tiles.Biomes.ShroomForest;
using MultidimensionMod.Walls;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace MultidimensionMod.Common.Globals.Projectiles
{
    public class MDGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool CantHurtDapper;
        public bool IsNecklaceEmpowered = false;
        public bool IsDart = false;
        public int DartItemType;
        public bool UsedWeaponIsGun = false;
        public bool bullet;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            Player player = Main.player[projectile.owner];
            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.type == ModContent.NPCType<MushroomHeir>())
            {
                SoundEngine.PlaySound(Sounds.CustomSounds.Gunshot with { Volume = 0.70f }, projectile.position);
            }
            if (player.GetModPlayer<MDPlayer>().SoulflameCharge >= player.GetModPlayer<MDPlayer>().MaxSoulflame && projectile.DamageType == DamageClass.Magic)
            {
                SoundEngine.PlaySound(Sounds.CustomSounds.Magic with { Volume = 1.50f }, projectile.position);
                IsNecklaceEmpowered = true;
                player.GetModPlayer<MDPlayer>().SoulflameCharge = 0;
            }
            if (source is EntitySource_ItemUse_WithAmmo ammoSource)
            {
                if (ammoSource.Item.useAmmo == AmmoID.Dart)
                {
                    DartItemType = ammoSource.AmmoItemIdUsed;
                }
            }
            if (source is EntitySource_ItemUse_WithAmmo bullet)
            {
                if (bullet.Item.useAmmo == AmmoID.Bullet)
                {
                    UsedWeaponIsGun = true;
                }
            }
            //Increase bullet and arrow velocity by 25%
            if (player.GetModPlayer<MDPlayer>().WarBrain && (projectile.arrow || projectile.AL().bullet))
            {
                projectile.velocity *= 1.25f;
            }
            base.OnSpawn(projectile, source);
        }

        public override void SetDefaults(Projectile entity)
        {
            if (entity.type == ProjectileID.PoisonDart || entity.type == ProjectileID.CursedDart || entity.type == ProjectileID.IchorDart
                 || entity.type == ProjectileID.CrystalDart || entity.type == ModContent.ProjectileType<StoneDartProj>() || entity.type == ModContent.ProjectileType<StarfeatherDartProj>())
            {
                entity.AL().IsDart = true;
            }
            if (entity.type == ProjectileID.Bullet || entity.type == ProjectileID.SilverBullet || entity.type == ProjectileID.MeteorShot
                 || entity.type == ProjectileID.PartyBullet || entity.type == ProjectileID.CursedBullet || entity.type == ProjectileID.IchorBullet
                  || entity.type == ProjectileID.CrystalBullet || entity.type == ProjectileID.NanoBullet || entity.type == ProjectileID.ExplosiveBullet
                   || entity.type == ProjectileID.BulletHighVelocity || entity.type == ProjectileID.VenomBullet || entity.type == ProjectileID.GoldenBullet
                    || entity.type == ProjectileID.ChlorophyteBullet || entity.type == ProjectileID.MoonlordBullet)
            {
                entity.AL().bullet = true;
            }
        }

        public override bool PreAI(Projectile projectile)
        {
            if (projectile.owner == Main.myPlayer && (projectile.aiStyle == ProjAIStyleID.Bobber || projectile.bobber) && projectile.shimmerWet)
            {
                Player player = Main.player[projectile.owner];
                MDPlayer modPlayer = player.GetModPlayer<MDPlayer>();
                if (modPlayer.shimmerproofHook)
                {
                    player.buffImmune[BuffID.Shimmer] = true;
                    modPlayer.currentlyShimmerFishing = true;
                }
            }
            return base.PreAI(projectile);
        }

        public override void AI(Projectile projectile)
        {
            Player player = Main.LocalPlayer;
            MDPlayer mdPlayer = Main.player[projectile.owner].GetModPlayer<MDPlayer>();
            if (projectile.owner == Main.myPlayer && projectile.type == Terraria.ID.ProjectileID.PureSpray)
                ConvertMush((int)(projectile.position.X + projectile.width / 2) / 16, (int)(projectile.position.Y + projectile.height / 2) / 16, 2);
            if (projectile.owner == Main.myPlayer && projectile.type == Terraria.ID.ProjectileID.MushroomSpray)
                ConvertMushDB((int)(projectile.position.X + projectile.width / 2) / 16, (int)(projectile.position.Y + projectile.height / 2) / 16, 2);
            /*if (projectile.aiStyle == 7)
            {
                if (player.GetModPlayer<MDPlayer>().chaosClaw)
                {
                    Rectangle rectangle = new Rectangle((int)projectile.position.X, (int)projectile.position.Y, projectile.width, projectile.height);
                    for (int e = 0; e < Main.maxNPCs; e++)
                    {
                        NPC npc = Main.npc[e];
                        if (rectangle.Intersects(npc.Hitbox) && !npc.friendly)
                        {
                            npc.AddBuff(BuffID.OnFire, 360);
                            npc.AddBuff(BuffID.Poisoned, 360);
                        }
                    }
                }
            }*/
            if (mdPlayer.shimmerproofHook && (projectile.aiStyle == ProjAIStyleID.Bobber || projectile.bobber) && projectile.shimmerWet && projectile.ai[1] < 0f)
            {
                if (Math.Abs(projectile.velocity.Y) <= 0.01f)
                {
                    projectile.velocity.Y = (float)Main.rand.Next(100, 500) * 0.015f;
                    projectile.velocity.X = (float)Main.rand.Next(-100, 101) * 0.015f;
                    projectile.wet = false;
                    projectile.lavaWet = false;
                    projectile.honeyWet = false;
                    projectile.shimmerWet = false;
                    projectile.netUpdate = true;
                }
                projectile.ai[1] += Main.rand.Next(1, 5);
                if (projectile.ai[1] >= 0f)
                {
                    projectile.ai[1] = 0f;
                    projectile.localAI[1] = 0f;
                    projectile.netUpdate = true;
                }
            }
            if (IsNecklaceEmpowered)
            {
                Lighting.AddLight(projectile.Center, 0f, 0.5f, 0.05f);
            }
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            Player player = Main.player[projectile.owner];
            if (projectile.AL().IsDart && player.GetModPlayer<MDPlayer>().DartKitBoost)
            {
                if (projectile.owner == Main.myPlayer && DartItemType > ItemID.None && Main.rand.NextFloat() < .2500f)
                {
                    Item.NewItem(projectile.GetSource_DropAsItem(), projectile.Hitbox, DartItemType, 1);
                }
            }
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[projectile.owner];
            float distanceToPlayer = Vector2.Distance(target.Center, player.Center);
            if (IsNecklaceEmpowered && projectile.DamageType == DamageClass.Magic)
            {
                modifiers.FinalDamage *= 2f;
            }
            if (player.GetModPlayer<MDPlayer>().CrystalBoost)
            {
                if (projectile.type == ProjectileID.CrystalBullet || projectile.type == ProjectileID.CrystalDart || projectile.type == ProjectileID.CrystalPulse
                     || projectile.type == ProjectileID.CrystalVileShardHead || projectile.type == ProjectileID.CrystalVileShardShaft || projectile.type == ProjectileID.CrystalLeafShot
                      || projectile.type == ProjectileID.RainbowCrystalExplosion || projectile.type == ProjectileID.CrystalStorm || projectile.type == ModContent.ProjectileType<PrismShards>() || projectile.type == ModContent.ProjectileType<MythosStaff>() || projectile.type == ModContent.ProjectileType<MythosRing>()
                       || projectile.type == ModContent.ProjectileType<MythosRing2>())
                {
                    modifiers.FinalDamage *= (int)(double)1.10f;
                }
            }
            Item heldItem = player.HeldItem;
            if (player.GetModPlayer<MDPlayer>().FarLens && UsedWeaponIsGun)
            {
                if (distanceToPlayer > 800)
                {
                    modifiers.CritDamage *= 1.10f;
                }
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[projectile.owner];
            float distanceToPlayer = Vector2.Distance(target.Center, player.Center);
            if (player.GetModPlayer<MDPlayer>().FarLens && UsedWeaponIsGun && distanceToPlayer > 800)
            {
                target.AddBuff(BuffID.CursedInferno, 300);
            }
            int damage = 60;
            if (player.GetModPlayer<MDPlayer>().Duaten && projectile.DamageType == DamageClass.Magic && IsNecklaceEmpowered)
            {
                Projectile.NewProjectile(player.GetSource_Accessory(new Item(ModContent.ItemType<DuatenAmulet>())), projectile.Center, new Vector2(0, 0), ModContent.ProjectileType<SeethingWaterPulse>(), damage, 0f, player.whoAmI);
            }
        }

        public void ConvertMushDB(int i, int j, int size = 4)
        {
            for (int k = i - size; k <= i + size; k++)
            {
                for (int l = j - size; l <= j + size; l++)
                {
                    if (!WorldGen.InWorld(k, l, 1) || !(Math.Abs(l - j) < Math.Sqrt(size * size + size * size)))
                    {
                        continue;
                    }

                    int tileType = Main.tile[k, l].TileType;
                    if (tileType == ModContent.TileType<MushroomBlockPlaced>())
                    {
                        Main.tile[k, l].TileType = TileID.MushroomBlock;
                        WorldGen.SquareTileFrame(k, l, true);
                        NetMessage.SendTileSquare(-1, k, l, 1);
                        break;
                    }

                    int wallType = Main.tile[k, l].WallType;
                    if (wallType == ModContent.WallType<MushroomBlockWallPlaced>())
                    {
                        Main.tile[k, l].WallType = WallID.Mushroom;
                        WorldGen.SquareWallFrame(k, l, true);
                        NetMessage.SendTileSquare(-1, k, l, 1);
                        break;
                    }
                }
            }
        }

        public override Color? GetAlpha(Projectile projectile, Color lightColor)
        {
            if (IsNecklaceEmpowered)
            {
                return Color.Green;
            }
            return null;
        }

        public void ConvertMush(int i, int j, int size = 4)
        {
            for (int k = i - size; k <= i + size; k++)
            {
                for (int l = j - size; l <= j + size; l++)
                {
                    if (!WorldGen.InWorld(k, l, 1) || !(Math.Abs(l - j) < Math.Sqrt(size * size + size * size)))
                    {
                        continue;
                    }

                    int tileType = Main.tile[k, l].TileType;

                    if (tileType == ModContent.TileType<Mycelium>())
                    {
                        Main.tile[k, l].TileType = TileID.Grass;
                        WorldGen.SquareTileFrame(k, l, true);
                        NetMessage.SendTileSquare(-1, k, l, 1);
                        break;
                    }
                    else if (tileType == ModContent.TileType<SporeStonePlaced>())
                    {
                        Main.tile[k, l].TileType = TileID.Stone;
                        WorldGen.SquareTileFrame(k, l, true);
                        NetMessage.SendTileSquare(-1, k, l, 1);
                        break;
                    }
                }
            }
        }

        public override void GrapplePullSpeed(Projectile projectile, Player player, ref float speed)
        {
            /*if (player.GetModPlayer<MDPlayer>().chaosClaw)
            {
                speed *= 1.3f;
            }*/
        }
    }
}