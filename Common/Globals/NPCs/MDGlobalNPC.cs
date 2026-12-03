using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Microsoft.Xna.Framework;
using MultidimensionMod.Biomes;
using MultidimensionMod.Buffs.Debuffs;
using MultidimensionMod.Common.Globals;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Common.Systems;
using MultidimensionMod.Dusts;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Summons;
//using MultidimensionMod.NPCs.Mire;
//using MultidimensionMod.NPCs.Inferno;
using MultidimensionMod.NPCs.Bosses.MushroomMonarch;
using MultidimensionMod.NPCs.FU;
using MultidimensionMod.NPCs.Madness;
using MultidimensionMod.NPCs.MushBiomes;
using MultidimensionMod.NPCs.Tundra;
using MultidimensionMod.Projectiles.Melee.Swords;
using MultidimensionMod.Tiles.Biomes.ShroomForest;
using MultidimensionMod.Utilities;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MultidimensionMod
{
	public class MDGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool Blaze;
		public bool Madness;
		public int MadnessTimer;
		public int MadnessCringe;
		public bool DrakePoison;
		public bool MarysWrath;
		public bool Nihil;
		public bool CantHurtDapper;
		public bool Accursed;
		public bool DimensionalShock;
		public bool hazed;
		public bool mildBurn;
		public bool MadnessEmpower;
        public bool TidalPull;
        public bool IlluminatedBuff;
        public int DebuffTimer;
        private readonly Dictionary<int, int> DebuffOwner = new();
        public bool SparkleLungs;

        public override void ResetEffects(NPC npc)
		{
			Blaze = false;
			Madness = false;
			DrakePoison = false;
			Nihil = false;
			Accursed = false;
			DimensionalShock = false;
			hazed = false;
			mildBurn = false;
			MadnessEmpower = false;
            TidalPull = false;
            IlluminatedBuff = false;
            SparkleLungs = false;

        }

		public int AccursedTimer = 0;

		public override void AI(NPC npc)
		{
			Player player = Main.LocalPlayer;
			if (Accursed)
			{
				AccursedTimer++;
				if (AccursedTimer == 120)
				{
                    Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(npc.Center.X + (float)Main.rand.Next(-300, 300), npc.Center.Y + (float)Main.rand.Next(-300, 300)), new Vector2(0, 0), ModContent.ProjectileType<AccursedStalker>(), 50, 0, Main.myPlayer);
					AccursedTimer = 0;
                }
			}
			if (!Accursed)
			{
				AccursedTimer = 0;
			}
		}

        public override void PostAI(NPC npc)
        {
            if (DebuffTimer > 0)
            {
                DebuffTimer--;
            }
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
		{
            Player player = Main.LocalPlayer;
			if (Blaze)
			{
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= 50;
                damage = 10;
            }
			if (Madness)
			{
				MadnessTimer++;
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}
				if (MadnessTimer >= 160)
				{
					MadnessCringe += 10; //Increases the damage this debuff does
					MadnessTimer = 0; //resets the time until the next level
				}
				if (MadnessCringe >= 50) //If the damage level would go above 50, it gets reset to 50 instead
				{
					MadnessCringe = 50; //Maximum damage the debuff can do
				}
				npc.lifeRegen -= MadnessCringe;
                damage = (MadnessCringe / 10);
            }
			if (!Madness)
			{
				MadnessTimer = 0;
				MadnessCringe = 0; //Resets the damage level of the debuff if it runs out
			}
			if (DrakePoison)
			{
				if (npc.type == ModContent.NPCType<IceDrakeJuvenile>()) //Does more damage to these enemy types
				{
					if (npc.lifeRegen > 0)
					{
						npc.lifeRegen = 0;
					}
					npc.lifeRegen -= 24;
                    damage = 6;
                }
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= 16;
                damage = 4;
            }
			if (DimensionalShock)
			{
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }
                npc.lifeRegen -= 60;
                damage = 10;
            }
            if (TidalPull)
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }
                npc.lifeRegen -= 30;
                damage = 5;
            }
            if (SparkleLungs)
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }
                npc.lifeRegen -= 15;
            }
            if (DebuffTimer > 0)
            {
                if (player.GetModPlayer<MDPlayer>().AlchLicense && npc.lifeRegen < 0)
                {
                    npc.lifeRegen = (int)((float)npc.lifeRegen * 1.50f);
                    damage = Math.Abs(npc.lifeRegen / 6);
                }
            }
        }

        #region Vanilla bestiary rewrites
        //Here we rewrite bestiary entries for vanilla enemies to fall in line with our own lore
        public override void SetBestiary(NPC npc, BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
			if (ModContent.GetInstance<MDConfig>().VanillaBestiaryRewrite)
			{
                if (npc.type == NPCID.EyeofCthulhu)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.EyeofCthulhu")
                    });
                }
                if (npc.type == NPCID.EaterofWorldsHead)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.EaterofWorlds")
                    });
                }
                if (npc.type == NPCID.BrainofCthulhu)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.BrainofCthulhu")
                    });
                }
                if (npc.type == NPCID.SkeletronHead)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Skeletron")
                    });
                }
                if (npc.type == NPCID.WallofFlesh)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.WallofFlesh")
                    });
                }
                if (npc.type == NPCID.Spazmatism)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Spazmatism")
                    });
                }
                if (npc.type == NPCID.Retinazer)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Retinazer")
                    });
                }
                if (npc.type == NPCID.TheDestroyer)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Destroyer")
                    });
                }
                if (npc.type == NPCID.SkeletronPrime)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.SkeletronPrime")
                    });
                }
                if (npc.type == NPCID.Plantera)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Plantera")
                    });
                }
                if (npc.type == NPCID.HallowBoss)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.EmpressofLight")
                    });
                }
                if (npc.type == NPCID.MoonLordCore)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.MoonLord")
                    });
                }
                if (npc.type == NPCID.WyvernHead)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Wyvern")
                    });
                }
                if (npc.type == NPCID.Wraith)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Wraith")
                    });
                }
                if (npc.type == NPCID.SeekerHead)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.WorldFeeder")
                    });
                }
                if (npc.type == NPCID.Paladin)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Paladin")
                    });
                }
                if (npc.type == NPCID.ChaosElemental)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.ChaosElemental")
                    });
                }
                if (npc.type == NPCID.VoodooDemon)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.VoodooDemon")
                    });
                }
                if (npc.type == NPCID.UndeadViking)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.UndeadViking")
                    });
                }
                if (npc.type == NPCID.Harpy)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Harpy")
                    });
                }
                if (npc.type == NPCID.TacticalSkeleton)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.TacticalSkeleton")
                    });
                }
                if (npc.type == NPCID.SkeletonCommando)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.SkeletonCommando")
                    });
                }
                if (npc.type == NPCID.SkeletonSniper)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.SkeletonSniper")
                    });
                }
                if (npc.type == NPCID.Demolitionist)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Demolitionist")
                    });
                }
                if (npc.type == NPCID.GoblinTinkerer)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.GoblinTinkerer")
                    });
                }
                if (npc.type == NPCID.ArmsDealer)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.ArmsDealer")
                    });
                }
                if (npc.type == NPCID.Mechanic)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Mechanic")
                    });
                }
                if (npc.type == NPCID.Steampunker)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Steampunker")
                    });
                }
                if (npc.type == NPCID.Cyborg)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Cyborg")
                    });
                }
                if (npc.type == NPCID.Princess)
                {
                    bestiaryEntry.Info.RemoveAll(e => e is FlavorTextBestiaryInfoElement);
                    bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
                    {
                        new FlavorTextBestiaryInfoElement("Mods.MultidimensionMod.Bestiary.VanillaBestiaryEdits.Princess")
                    });
                }
            }
        }
        #endregion

        public override void ModifyHitPlayer(Terraria.NPC npc, Terraria.Player target, ref Terraria.Player.HurtModifiers modifiers)
        {
            if (hazed)
                modifiers.IncomingDamageMultiplier *= 0.85f;
			if(MadnessEmpower)
				modifiers.IncomingDamageMultiplier *= 1.2f;
        }
        public override void ModifyHitNPC(Terraria.NPC npc, Terraria.NPC target, ref Terraria.NPC.HitModifiers modifiers)
        {
            if (hazed)
                modifiers.FinalDamage *= 0.85f;
        }

        public override void ModifyIncomingHit(Terraria.NPC npc, ref Terraria.NPC.HitModifiers modifiers)
        {
			if(MadnessEmpower)
				modifiers.FinalDamage *= .3f;
            if (mildBurn)
                modifiers.Defense *= .90f;
            if (TidalPull)
                if (!npc.boss)
                    modifiers.Knockback *= 1.25f;

        }

        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            for (int n = 0; n < 3; n++)
            {
                if (player.GetModPlayer<MDPlayer>().AstralEye && hit.Crit)
                {
                    int boulderDamage = (int)player.GetBestClassDamage().ApplyTo(40);
                    Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(npc.Center.X + (float)Main.rand.Next(-300, 300), npc.Center.Y + (float)Main.rand.Next(-300, 300)), new Vector2(0, 0), ModContent.ProjectileType<OffensiveParticle>(), boulderDamage, 0, Main.myPlayer);
                }
                if (player.GetModPlayer<MDPlayer>().CreationMedallionP && hit.Crit)
                {
                    int starDamage = (int)player.GetBestClassDamage().ApplyTo(100);
                    Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(npc.Center.X + (float)Main.rand.Next(-300, 300), npc.Center.Y + (float)Main.rand.Next(-300, 300)), new Vector2(0, 0), ModContent.ProjectileType<OffensiveParticleA>(), starDamage, 0, Main.myPlayer);
                }
            }
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[projectile.owner];
            for (int n = 0; n < 3; n++)
            {
                if (player.GetModPlayer<MDPlayer>().AstralEye && hit.Crit && player.GetModPlayer<MDPlayer>().MatterCreationTimer == 0)
                {
                    int boulderDamage = (int)player.GetBestClassDamage().ApplyTo(40);
                    Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(npc.Center.X + (float)Main.rand.Next(-300, 300), npc.Center.Y + (float)Main.rand.Next(-300, 300)), new Vector2(0, 0), ModContent.ProjectileType<OffensiveParticle>(), boulderDamage, 0, Main.myPlayer);
                    player.GetModPlayer<MDPlayer>().MatterCreationTimer = 60;
                }
                if (player.GetModPlayer<MDPlayer>().CreationMedallionP && hit.Crit && player.GetModPlayer<MDPlayer>().MatterCreationTimer == 0)
                {
                    int starDamage = (int)player.GetBestClassDamage().ApplyTo(100);
                    Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(npc.Center.X + (float)Main.rand.Next(-300, 300), npc.Center.Y + (float)Main.rand.Next(-300, 300)), new Vector2(0, 0), ModContent.ProjectileType<OffensiveParticleA>(), starDamage, 0, Main.myPlayer);
                    player.GetModPlayer<MDPlayer>().MatterCreationTimer = 60;
                }
            }
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
		{
			if(MadnessEmpower)
			{
				Dust.NewDust(npc.position, npc.width, npc.height, Main.rand.NextBool(2) ? DustID.YellowTorch : 54);
            	Dust.NewDust(npc.position, npc.width, npc.height, Main.rand.NextBool(2) ? DustID.YellowTorch : 54);
			}
			if (Blaze)
			{
				if (Main.rand.Next(4) < 3)
				{
					int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.CrimsonTorch, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 3.5f);
					Main.dust[dust].noGravity = true;
					Main.dust[dust].velocity *= 1.8f;
					Main.dust[dust].velocity.Y -= 0.5f;
					if (Main.rand.NextBool(4))
					{
						Main.dust[dust].noGravity = false;
						Main.dust[dust].scale *= 0.5f;
					}
				}
				Lighting.AddLight(npc.position, 0.1f, 0.2f, 0.7f);
			}
            if (MarysWrath)
            {
                if (Main.rand.Next(6) < 3)
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.Blood, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 1f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }
            if (Nihil)
            {
                if (Main.rand.Next(6) < 3)
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, ModContent.DustType<DarkDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 1.8f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }
            if (DimensionalShock)
            {
                if (Main.rand.Next(6) < 3)
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.Electric, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 0.7f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }
            if (Accursed)
			{
                if (Main.rand.NextBool(6))
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width, npc.height, ModContent.DustType<AccursedGhost>(), 0, -2, 30, default(Color), 1.0f);
                }
            }
            if (TidalPull)
            {
                if (Main.rand.Next(4) < 3)
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.Water, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 3.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.10f;
                    Main.dust[dust].velocity.X = Main.rand.NextFloat(-0.30f, 0.30f);
                    if (Main.rand.NextBool(4))
                    {
                        Main.dust[dust].scale *= 0.5f;
                    }
                }
            }
            if (IlluminatedBuff)
            {
                Lighting.AddLight(npc.position, 0.05f, 0.2f, 0.8f);
            }
            /*if (hazed)
            {
                if (Main.rand.NextBool(60))
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, ModContent.DustType<MoonpowderDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 0.7f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }
            if (mildBurn)
            {
                if (Main.rand.NextBool(60))
                {
                    int dust = Dust.NewDust(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, ModContent.DustType<SunpowderDust>(), npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 0.7f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }*/
        }

        public override Color? GetAlpha(NPC npc, Color drawColor)
		{
			if (Nihil)
			{
                return Color.Black;
            }
			if (Accursed)
			{
				return Color.Purple;
			}
			return null;
		}

        public override void OnKill(NPC npc)
        {
            if (npc.type == NPCID.EaterofWorldsHead)
            {
                DownedSystem.downedEaterOfWorlds = true;
            }
            if (npc.type == NPCID.BrainofCthulhu)
            {
                DownedSystem.downedBrainOfCthulhu = true;
            }
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.InModBiome<FrozenUnderworld>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
			{
				pool.Clear();
				//pool.Add(ModContent.NPCType<IceDemon>(), 0.3f);
				pool.Add(ModContent.NPCType<Victim>(), 0.08f);
				//pool.Add(ModContent.NPCType<VeilImp>(), 0.2f);
				pool.Add(ModContent.NPCType<Dusty>(), 0.07f);
				if (Main.hardMode)
				{
                    pool.Add(ModContent.NPCType<Ashton>(), 0.06f);
                }
			}
			if (spawnInfo.Player.InModBiome<MadnessMoon>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
				pool.Clear();
				pool.Add(ModContent.NPCType<MadnessBat>(), MDHelper.GetNightProgress() * 1.5f);
				pool.Add(ModContent.NPCType<MadnessDog>(), MDHelper.GetNightProgress() * 1.5f);
				pool.Add(ModContent.NPCType<Madman>(), MDHelper.GetNightProgress() * 1.5f);
				if (Main.hardMode)
                {
					pool.Add(ModContent.NPCType<MadnessBat2>(), MDHelper.GetNightProgress() * 1.5f);
				}
			}
            if (spawnInfo.Player.InModBiome<ShroomForest>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
            {
                pool.Clear();
                if (Main.dayTime)
                {
                    pool.Add(ModContent.NPCType<CapBunny>(), 0.5f);
                    pool.Add(ModContent.NPCType<Puffer>(), 0.25f);
                    pool.Add(ModContent.NPCType<Mushbug>(), 0.35f);
                    pool.Add(ModContent.NPCType<MushbugBaby>(), 0.30f);
                    pool.Add(ModContent.NPCType<MushSlime>(), 0.40f);
                }
                pool.Add(ModContent.NPCType<Hovercap>(), 0.35f);
                if (spawnInfo.Player.FindItem(ModContent.ItemType<IntimidatingMushroom>()) > 0)
				{
                    if ((Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType == ModContent.TileType<MyceliumSandPlaced>() || Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType == ModContent.TileType<Mycelium>()) && !NPC.AnyNPCs(ModContent.NPCType<MonarchSlep>()) && !NPC.AnyNPCs(ModContent.NPCType<MushroomMonarch>()) && spawnInfo.Player.InModBiome(ModContent.GetInstance<ShroomForest>()))
                        pool.Add(ModContent.NPCType<MonarchSlep>(), 0.35f);
                }
				else
				{
                    if ((Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType == ModContent.TileType<MyceliumSandPlaced>() || Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType == ModContent.TileType<Mycelium>()) && !NPC.AnyNPCs(ModContent.NPCType<MonarchSlep>()) && !NPC.AnyNPCs(ModContent.NPCType<MushroomMonarch>()) && spawnInfo.Player.InModBiome(ModContent.GetInstance<ShroomForest>()))
                        pool.Add(ModContent.NPCType<MonarchSlep>(), 0.12f);
                }
                if (!Main.dayTime)
                {
                    pool.Add(NPCID.DemonEye, 0.4f);
                    pool.Add(NPCID.DemonEye2, 0.4f);
                    pool.Add(NPCID.PurpleEye, 0.4f);
                    pool.Add(NPCID.PurpleEye2, 0.4f);
                    pool.Add(NPCID.GreenEye, 0.4f);
                    pool.Add(NPCID.GreenEye2, 0.4f);
                    pool.Add(NPCID.DialatedEye, 0.4f);
                    pool.Add(NPCID.DialatedEye2, 0.4f);
                    pool.Add(NPCID.CataractEye, 0.4f);
                    pool.Add(NPCID.CataractEye2, 0.4f);
                    pool.Add(NPCID.SleepyEye, 0.4f);
                    pool.Add(NPCID.SleepyEye2, 0.4f);
                    if (Main.halloween)
                    {
                        pool.Add(NPCID.DemonEyeOwl, 0.2f);
                        pool.Add(NPCID.DemonEyeSpaceship, 0.2f);
                    }
                }
            }
            /*if (spawnInfo.Player.InModBiome<TheDragonHoard>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
			{
                pool.Clear();
            }
            if (spawnInfo.Player.InModBiome<TheDragonBurrow>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
			{
                pool.Clear();
            }
            if (spawnInfo.Player.InModBiome<TheShroudedMire>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
			{
                pool.Clear();
				if (!Main.dayTime)
				{
					if (NPC.CountNPCS(ModContent.NPCType<MireSkulker>()) < 4)
                        pool.Add(ModContent.NPCType<MireSkulker>(), .25f);
                    pool.Add(ModContent.NPCType<BogFrog>(), .08f);
                    pool.Add(ModContent.NPCType<Newt>(), .06f);
                    pool.Add(ModContent.NPCType<Mossling>(), 0.2f);
                    pool.Add(ModContent.NPCType<Mosster>(), 0.05f);
                    if (!spawnInfo.Water)
                    {
                        pool.Add(ModContent.NPCType<MoonMorpho>(), .08f);
                        if (NPC.downedBoss2)
                        {
                            pool.Add(ModContent.NPCType<Miresquito>(), .10f);
                        }
                    }
                    if (spawnInfo.Water)
                        pool.Add(ModContent.NPCType<FogAngler>(), 0.3f);
                }
				else if (Main.dayTime)
				{
                    pool.Add(ModContent.NPCType<Stalker>(), 0.2f);
                }
            }
            if (spawnInfo.Player.InModBiome<TheLakeDepths>() && !spawnInfo.Player.ZoneTowerNebula && !spawnInfo.Player.ZoneTowerSolar && !spawnInfo.Player.ZoneTowerStardust && !spawnInfo.Player.ZoneTowerVortex)
			{
                pool.Clear();
                pool.Add(ModContent.NPCType<LakeBat>(), 0.1f);
                pool.Add(ModContent.NPCType<Mossling>(), 0.2f);
                if (spawnInfo.Water)
				{
                    pool.Add(ModContent.NPCType<DrifterSpawner>(), 1f);
                    pool.Add(ModContent.NPCType<FogAngler>(), 0.3f);
                    if (NPC.CountNPCS(ModContent.NPCType<DepthAngler>()) < 3)
                        pool.Add(ModContent.NPCType<DepthAngler>(), 0.5f);
					pool.Add(ModContent.NPCType<Finfly>(), 0.2f);
					pool.Add(ModContent.NPCType<Biofeeder>(), 0.2f);
                    pool.Add(ModContent.NPCType<Bloatleech>(), 0.15f);
                    pool.Add(ModContent.NPCType<Lecharvis>(), 0.3f);
                }
            }*/
        }

        public void DebuffTimeSetter(NPC npc, Player player, int time)
        {
            if (DebuffTimer <= 0)
            {
                DebuffTimer = time;
            }
        }
    }
}