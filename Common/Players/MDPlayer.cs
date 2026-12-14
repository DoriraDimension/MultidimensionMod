using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using MultidimensionMod.Achievements;
using MultidimensionMod.Base;
using MultidimensionMod.Biomes;
using MultidimensionMod.Buffs.Ability;
using MultidimensionMod.Buffs.Cooldowns;
using MultidimensionMod.Buffs.Debuffs;
using MultidimensionMod.Buffs.Misc;
using MultidimensionMod.Dusts;
using MultidimensionMod.Items;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Bags;
using MultidimensionMod.Items.Drives;
using MultidimensionMod.Items.Fishing;
using MultidimensionMod.Items.Fishing.Crates;
using MultidimensionMod.Items.Permabuffs;
using MultidimensionMod.Items.Placeables;
using MultidimensionMod.Items.Souls;
using MultidimensionMod.Projectiles;
using MultidimensionMod.Projectiles.Magic;
using MultidimensionMod.Projectiles.Summon.Minions;
using MultidimensionMod.Projectiles.Summon.Sentries;
using MultidimensionMod.Projectiles.Typeless;
using MultidimensionMod.Tiles;
using MultidimensionMod.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace MultidimensionMod.Common.Players
{
    public class MDPlayer : ModPlayer
    {
        public bool Healthy;
        public bool Blaze;
        public bool SmileyJr = false;
        public bool IgnaenHead = false;
        public bool StarvingLarva = false;
        private bool FoodBuffUpgradedByStarvingLarva = false;
        private int LastFoodBuffType = -1;
        public bool Probe = false;
        public Item DiggerEngine;
        public bool HunterEye = false;
        public bool DesireEye = false;
        public bool NightEye = false;
        public bool ExplorerEye = false;
        public bool FisherEye = false;
        public bool PureEye = false;
        public bool OmniAllSee = false;
        public Item EyeoftheHunter;
        public Item EyeoftheNightwalker;
        public Item EyeofDesire;
        public Item EyeoftheExplorer;
        public Item EyeoftheFisher;
        public Item EyeofthePurifier;
        public bool EyesShouldChange;
        public bool Geodes;
        public bool Madness;
        public int MadnessTimer;
        public int MadnessCringe;
        public bool CalmMind;
        public bool DrakePoison = false;
        public bool NeroSet = false;
        public bool SinnerSet = false;
        public bool MonarchHeart = false;
        public int delayedHealValue = 0;
        public int firstTickHeal = 0;
        public bool DrakeShield = false;
        public Item DrakescaleShield;
        public bool DesertNeck = false;
        public int SoulflameCharge = 0;
        public int MaxSoulflame = 100;
        public int MagicHitCooldown = 0;
        public bool Symbio = false;
        public int GiveBirth;
        public bool SymbioAuraIsVisible;
        public bool Stem = false;
        public bool manaSick = false;
        public int manaSickTimer;
        public bool FungusPrayer = false;
        public bool MushiumSet = false;
        public bool IndigoMode = false;
        public bool CrippledHealing = false;
        public bool TwinPrayer = false;
        public bool awakenedFlamescar = false;
        public int flamescarReset = 0;
        public bool DragonsGuard = false;
        public bool OrnateVeil = false;
        public Item OrnateBand;
        public int veilReset = 0;
        public bool chaosClaw = false;
        public bool GripMinion = false;
        public bool SkulkerShell = false;
        public bool ImpactTreads = false;
        public bool ImpactSpeedReached = false;
        public bool ImpactReady = false;
        public bool FogLantern = false;
        public float FogProgress = 0f;
        public float FogLanternThreshold = 0.7f;
        public bool SpiderNecklace = false;
        public bool starBless = false;
        public Item DivineStarBlessing;
        public bool herbBook = false;
        public bool currentlyShimmerFishing = false;
        public bool shimmerproofHook = false;
        #region Custom Sword Swing Fields
        public int swingDir = 1;
        public Vector2 currentArmPosition = Vector2.Zero;
        public float currentArmRotation = 0;
        public Vector2 startingDirection = Vector2.Zero;
        public float progress = 0;
        #endregion
        public bool AngelBelt = false;
        public bool hiveNugget = false;
        public bool EggPouch = false;
        public int EggBirth = 0;
        public bool TidalPull = false;
        public bool AstralEye = false;
        public bool CreationMedallionP = false;
        public int MatterCreationTimer = 0;
        public Item CreationMedaillon;
        public bool IlluminatedBuff = false;
        public int TotalMoneyCollectedByKevin = 0;
        private int riftCheckTimer;
        public bool IsRiftPatchActive = false;
        public bool DartKitBoost = false;
        public bool AlchLicense = false;
        public bool DrakeMead = false;
        public float DrakeMeadTicker = 0;
        public bool MeatballProjResist = false;
        public bool SpineKBResist = false;
        public bool BerryReflection = false;
        public bool GPepperSpeed = false;
        public bool CrystalBoost = false;
        private bool WasTorchGodActive;
        private bool awaitingTorchGodReward;
        private int torchGodRewardCheckTimer;
        public bool HellfireAdd = false;
        public float HellfireHeat;
        public float HellfireHeatMax = 5f;
        public bool WasRocketFlying = false;
        public bool FairyAdd = false;
        public bool WasFastRunning = false;
        public bool FlurryAdd = false;
        public bool SailfishAdd = false;
        public bool Frocket = false;
        public bool GABoots = false;
        public bool HoneyHealthy = false;
        #region Camera controls
        public bool CameraFocusActive;
        public bool CameraReturning;
        public Vector2 CameraFocusTarget;
        public Vector2 CameraPosition;
        public float CameraFocusSpeed = 0.08f;
        #endregion
        #region Screenshakage
        public float ScreenShakeIntensity;
        public int ScreenShakeTime;
        #endregion
        public bool FarLens = false;
        public bool WarBrain = false;
        public bool GodWater = false;
        public int GodWaterCooldown;
        public bool Duaten = false;

        public override void ResetEffects()
        {
            SmileyJr = false;
            IgnaenHead = false;
            Blaze = false;
            StarvingLarva = false;
            Healthy = false;
            Probe = false;
            HunterEye = false;
            DesireEye = false;
            NightEye = false;
            ExplorerEye = false;
            FisherEye = false;
            PureEye = false;
            OmniAllSee = false;
            Geodes = false;
            Madness = false;
            DrakePoison = false;
            NeroSet = false;
            SinnerSet = false;
            MonarchHeart = false;
            DrakeShield = false;
            DesertNeck = false;
            Symbio = false;
            Stem = false;
            FungusPrayer = false;
            MushiumSet = false;
            CrippledHealing = false;
            TwinPrayer = false;
            DragonsGuard = false;
            OrnateVeil = false;
            chaosClaw = false;
            GripMinion = false;
            SkulkerShell = false;
            ImpactTreads = false;
            FogLantern = false;
            SpiderNecklace = false;
            starBless = false;
            herbBook = false;
            shimmerproofHook = false;
            currentlyShimmerFishing = false;
            AngelBelt = false;
            hiveNugget = false;
            EggPouch = false;
            TidalPull = false;
            AstralEye = false;
            CreationMedallionP = false;
            IlluminatedBuff = false;
            DartKitBoost = false;
            AlchLicense = false;
            DrakeMead = false;
            MeatballProjResist = false;
            SpineKBResist = false;
            BerryReflection = false;
            GPepperSpeed = false;
            CrystalBoost = false;
            HellfireAdd = false;
            FairyAdd = false;
            FlurryAdd = false;
            SailfishAdd = false;
            Frocket = false;
            GABoots = false;
            HoneyHealthy = false;
            FarLens = false;
            WarBrain = false;
            GodWater = false;
        }
        public override void UpdateDead()
        {
            if (!Symbio)
            {
                GiveBirth = 0;
            }
            delayedHealValue = 0;
            SoulflameCharge = 0;
        }

        public override void UpdateEquips()
        {
            if (!Symbio)
            {
                GiveBirth = 0;
            }
            if (!MonarchHeart)
            {
                delayedHealValue = 0;
            }
            if (!DesertNeck)
            {
                SoulflameCharge = 0;
            }
            if (Stem)
            {
                //Check if the player has mana sickness from consuming a mana potion and Indigo Injection is not currently on cooldown
                if (Player.manaSick && Player.whoAmI == Main.myPlayer && !Player.HasBuff(ModContent.BuffType<InjectionCooldown>()))
                {
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/StemActivate"));
                    //Inflict Indigo Injection and start cooldown timer
                    Player.AddBuff(ModContent.BuffType<IndigoInjection>(), 360);
                    Player.AddBuff(ModContent.BuffType<InjectionCooldown>(), 12360);
                }
            }
            if (GABoots)
            {
                Player.accRunSpeed = 6f;
            }
        }

        public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
        {
            if (DesertNeck)
            {
                //Make magic weapons cost no mana if soulflame is currently full
                if (SoulflameCharge >= MaxSoulflame)
                {
                    mult = 0;
                }
            }
        }

        public override void PreUpdate()
        {
            //Player has the Heart of the Monarch equipped and potion sickness has run out (Also happens when first spawning after dying or joining a world)
            if (MonarchHeart && !Player.HasBuff(BuffID.PotionSickness) && !Player.dead)
            {
                int healDividing = 4; //The value we want to divide the damage with
                firstTickHeal++;
                if (firstTickHeal == 1) //So it only happens once
                {
                    Player.Heal(delayedHealValue / healDividing); //Heal for one quarter of the collected damage
                    delayedHealValue = 0;
                }
                if (firstTickHeal >= 2)
                {
                    firstTickHeal = 2; //Keep value on 2 until it is reset
                }
            }
            if (awakenedFlamescar)
            {
                flamescarReset++;
                if (flamescarReset == 1200)
                {
                    awakenedFlamescar = false;
                    flamescarReset = 0;
                    Player.AddBuff(ModContent.BuffType<InnerEmber>(), 600);
                }
            }
            #region Ornate Band debuff deflection
            if (OrnateVeil && veilReset == 0)
            {
                if (Player.HasBuff(BuffID.OnFire))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.OnFire);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.OnFire, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.OnFire3))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.OnFire3);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.OnFire3, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.ShadowFlame))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.ShadowFlame);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.ShadowFlame, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.Frostburn))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.Frostburn);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.Frostburn, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.Frostburn2))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.Frostburn2);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.Frostburn2, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.Poisoned))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.Poisoned);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.Poisoned, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.Venom))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.Venom);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.Venom, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.CursedInferno))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.CursedInferno);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.CursedInferno, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(BuffID.Electrified))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(BuffID.Electrified);
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(BuffID.Electrified, 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(ModContent.BuffType<BlazingSuffering>()))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(ModContent.BuffType<BlazingSuffering>());
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(ModContent.BuffType<BlazingSuffering>(), 600);
                        }
                    }
                    veilReset = 1200;
                }
                else if (Player.HasBuff(ModContent.BuffType<Madness>()))
                {
                    Item item = OrnateBand;
                    Player.ClearBuff(ModContent.BuffType<Madness>());
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/ManaBurst"));
                    for (int m = 0; m < Main.maxNPCs; m++)
                    {
                        NPC npc = Main.npc[m];
                        if (!npc.active || npc.friendly || npc.dontTakeDamage)
                            continue;

                        float npcDist = (npc.Center - Player.Center).Length();
                        float debuffDistance = 800;

                        if (npcDist < debuffDistance)
                        {
                            npc.AddBuff(ModContent.BuffType<Madness>(), 600);
                        }
                    }
                    veilReset = 1200;
                }
            }
            if (veilReset > 0)
            {
                veilReset--;
            }
            #endregion
            if (AstralEye || CreationMedallionP)
            {
                MatterCreationTimer--;
                if (MatterCreationTimer < 0)
                {
                    MatterCreationTimer = 0;
                }
            }
            if (DesertNeck)
            {
                MagicHitCooldown--;
                if (MagicHitCooldown < 0)
                {
                    MagicHitCooldown = 0;
                }
            }
            if (FairyAdd)
            {
                WasFastRunning = Math.Abs(Player.velocity.X) >= Player.accRunSpeed * 1.8f;
            }
            if (GodWater || Duaten)
            {
                GodWaterCooldown--;
                if (GodWaterCooldown < 0)
                {
                    GodWaterCooldown = 0;
                }
            }
        }

        public override void PostUpdate()
        {
            Player player = Player;

            if (!player.dead || player.active)
            {
                if (player.ZoneOverworldHeight && !IsRiftPatchActive && player.ownedProjectileCounts[ModContent.ProjectileType<DimensionalRift>()] < 1)
                {
                    riftCheckTimer++;

                    // Check for rift spawn opportunity every 10 seconds.
                    if (riftCheckTimer >= 600)
                    {
                        int progressionBasedRiftChance = 10000;
                        if (NPC.downedPlantBoss)
                        {
                            progressionBasedRiftChance = 8000;
                        }
                        else if (NPC.downedMoonlord)
                        {
                            progressionBasedRiftChance = 6000;
                        }

                        riftCheckTimer = 0;
                        // 1 in 100 chance per check.
                        if (Main.netMode != NetmodeID.MultiplayerClient && Main.rand.NextBool(progressionBasedRiftChance))
                        {
                            Vector2 spawnPosition = player.Center
                                + new Vector2(0f, -300f);

                            Projectile.NewProjectile(player.GetSource_FromThis(), spawnPosition, Vector2.Zero, ModContent.ProjectileType<DimensionalRift>(), 0, 0f, player.whoAmI);
                        }
                    }
                }
            }
            //Drop Torch God soul when receiving Torch God's Blessing
            if (!Player.happyFunTorchTime && WasTorchGodActive)
            {
                awaitingTorchGodReward = true;
                torchGodRewardCheckTimer = 600;
            }
            WasTorchGodActive = Player.happyFunTorchTime;
            if (awaitingTorchGodReward)
            {
                if (player.HasItem(ItemID.TorchGodsFavor))
                {
                    awaitingTorchGodReward = false;
                    Main.NewText("Torch God completed!");
                    Player.QuickSpawnItem(Player.GetSource_FromThis(), ModContent.ItemType<TorchSoul>(), 1);
                }
                else
                {
                    torchGodRewardCheckTimer--;

                    if (torchGodRewardCheckTimer <= 0)
                    {
                        awaitingTorchGodReward = false;
                    }
                }
            }
            if (HellfireAdd)
            {
                //Hellfire Treads build up heat as you run
                if (Math.Abs(player.velocity.X) >= player.accRunSpeed)
                {
                    HellfireHeat += 0.050f;
                }
                //Cap heat so you can't burn yourself alive in the hubris of your own making
                if (HellfireHeat >= 5f && !Main.zenithWorld)
                {
                    HellfireHeat = 5f;
                }
                //Add burning debuff for 3 seconds continuously until the player expends heat. Only works in zenith worlds where the cap doesn't exist.
                else if (HellfireHeat > 5f)
                {
                    player.AddBuff(BuffID.Burning, 180);
                }
                //Expend all built up heat for an upwards boost
                bool rocketFlying = player.rocketFrame;
                if (HellfireAdd && rocketFlying && !WasRocketFlying)
                {
                    player.velocity.Y -= HellfireHeat * 2f;
                    HellfireHeat = 0f;
                }
                WasRocketFlying = rocketFlying;
            }
            bool onGround = Collision.SolidCollision(Player.position + new Vector2(0, Player.height), Player.width, 2, true);
            if (ImpactTreads && ImpactReady && onGround)
            {
                int damage = 40;
                SoundEngine.PlaySound(SoundID.NPCDeath14, Player.position);
                Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<ImpactTreads>())), Player.Center.X, Player.Center.Y + 10, 0f, 0f, ModContent.ProjectileType<ImpactTreadsImpact>(), damage, 0f, Player.whoAmI);
                ImpactReady = false;
            }
            if (Frocket && ImpactReady && onGround)
            {
                int damage = 70;
                SoundEngine.PlaySound(SoundID.NPCDeath14, Player.position);
                Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<FrocketSlammer>())), Player.Center.X, Player.Center.Y + 10, 0f, 0f, ModContent.ProjectileType<FrocketSlammerImpact>(), damage, 0f, Player.whoAmI);
                ImpactReady = false;
            }
        }

        public override void PostUpdateBuffs()
        {
        }

        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            return new[]
            {
                new Item (ModContent.ItemType<SusPackage>()),
                new Item (ModContent.ItemType<AdminNote>()),
                new Item (ModContent.ItemType<AdminBeacon>()),
            };
        }

        #region fishing catches
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (attempt.uncommon && !attempt.inLava && !attempt.inHoney && !currentlyShimmerFishing && Main.rand.NextBool(5)) //Replaces any uncommon fishing item with an Energy Fish with a 1/5 chance
            {
                itemDrop = ModContent.ItemType<EnergyFish>();
                return;
            }
            if (Player.ZonePurity)
            {
                if (attempt.questFish == ModContent.ItemType<Woodfisk>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<Woodfisk>();
                        return;
                    }
                }
            }
            if (currentlyShimmerFishing)
            {
                ModContent.GetInstance<ShimmerFishAchievement>().ShimmerFishCondition.Complete();
                itemDrop = ModContent.ItemType<StargazerBass>();
                if (attempt.common && !attempt.uncommon && !attempt.rare && !attempt.veryrare && !attempt.legendary && Main.rand.NextBool())
                {
                    itemDrop = ModContent.ItemType<ShieldedAetherfish>();
                }
                if (attempt.rare && !attempt.veryrare && !attempt.legendary && Main.rand.NextBool())
                {
                    itemDrop = ModContent.ItemType<TreasureClam>();
                }
                if (attempt.veryrare && !attempt.legendary && Main.rand.NextBool())
                {
                    itemDrop = ModContent.ItemType<ShimmerCarp>();
                }
                if (attempt.questFish == ModContent.ItemType<SelfSimilarStarfish>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<SelfSimilarStarfish>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<PenroseFish>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<PenroseFish>();
                        return;
                    }
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<ShroomForest>()))
            {
                if (attempt.common)
                {
                    itemDrop = ModContent.ItemType<SpottedCapster>();
                }
                if (attempt.rare)
                {
                    itemDrop = ModContent.ItemType<ScarletWetworm>();
                }
                if (attempt.veryrare)
                {
                    itemDrop = ModContent.ItemType<SpottedCaptain>();
                }
                if (attempt.questFish == ModContent.ItemType<Pufftail>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<Pufftail>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<FishroomMonarch>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<FishroomMonarch>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<MyceliumCrate>() : ModContent.ItemType<MushroomCrate>();
                }
            }
            /*if (Player.InModBiome(ModContent.GetInstance<TheDragonHoard>()))
            {
                itemDrop = ItemID.RockLobster;
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.Bass;
                }
                if (attempt.common && !Main.dayTime)
                {
                    itemDrop = ModContent.ItemType<TuffCarp>();
                }
                if (attempt.veryrare && Main.dayTime)
                {
                    itemDrop = ModContent.ItemType<TuffCarp>();
                }
                if (attempt.veryrare && Main.dayTime)
                {
                    itemDrop = ModContent.ItemType<HeatsparkGoldfish>();
                }
                if (attempt.questFish == ModContent.ItemType<DragonKoi>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<DragonKoi>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<JadeArowana>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<JadeArowana>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<DragonCrate>() : ModContent.ItemType<ScorchedCrate>();
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<TheDragonBurrow>()))
            {
                itemDrop = ItemID.RockLobster;
                if (attempt.rare)
                {
                    itemDrop = ModContent.ItemType<HeatsparkGoldfish>();
                }
                if (attempt.questFish == ModContent.ItemType<DragonKoi>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<DragonKoi>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<JadeArowana>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<JadeArowana>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<DragonCrate>() : ModContent.ItemType<ScorchedCrate>();
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<TheShroudedMire>()))
            {
                itemDrop = ItemID.NeonTetra;
                if (attempt.rare)
                {
                    itemDrop = ItemID.VariegatedLardfish;
                }
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.DoubleCod;
                }
                if (attempt.common)
                {
                    itemDrop = ModContent.ItemType<Mudskipper>();
                }
                if (attempt.rare)
                {
                    itemDrop = ModContent.ItemType<SpiritCrawfish>();
                }
                if (attempt.questFish == ModContent.ItemType<BogfinKoi>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<BogfinKoi>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<Miresquitofish>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<Miresquitofish>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<MurkyCrate>() : ModContent.ItemType<MossyCrate>();
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<TheLakeDepths>()))
            {
                itemDrop = ItemID.NeonTetra;
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.VariegatedLardfish;
                }
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.DoubleCod;
                }
                if (attempt.common)
                {
                    itemDrop = ModContent.ItemType<Mudskipper>();
                }
                if (attempt.veryrare)
                {
                    itemDrop = ModContent.ItemType<SpiritCrawfish>();
                }
                if (attempt.questFish == ModContent.ItemType<BogfinKoi>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<BogfinKoi>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<Miresquitofish>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<Miresquitofish>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<MurkyCrate>() : ModContent.ItemType<MossyCrate>();
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<HarmonyCaverns>()))
            {
                itemDrop = ItemID.Bass;
                if (attempt.rare)
                {
                    itemDrop = ItemID.GreenJellyfish;
                }
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.ArmoredCavefish;
                }
                if (attempt.common)
                {
                    itemDrop = ModContent.ItemType<HeartleafFlatfish>();
                }
                if (attempt.veryrare)
                {
                    itemDrop = ModContent.ItemType<HerbalNibbler>();
                }
                if (attempt.questFish == ModContent.ItemType<TheWhole>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<TheWhole>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<BloomSnail>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<BloomSnail>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<UnityCrate>() : ModContent.ItemType<HarmonyCrate>();
                }
            }
            if (Player.InModBiome(ModContent.GetInstance<Scrapyard>()))
            {
                itemDrop = ItemID.Shrimp;
                if (attempt.common)
                {
                    itemDrop = ItemID.Tuna;
                }
                if (attempt.uncommon)
                {
                    itemDrop = ItemID.RedSnapper;
                }
                if (attempt.common)
                {
                    itemDrop = ModContent.ItemType<DarkStarfish>();
                }
                if (attempt.rare && Main.hardMode)
                {
                    itemDrop = ModContent.ItemType<GlitchFish>();
                }
                if (attempt.questFish == ModContent.ItemType<ScrapSearcher>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<ScrapSearcher>();
                        return;
                    }
                }
                if (attempt.questFish == ModContent.ItemType<EternalOroboros>())
                {
                    if (attempt.uncommon)
                    {
                        itemDrop = ModContent.ItemType<EternalOroboros>();
                        return;
                    }
                }
                if (!attempt.inLava && !attempt.inHoney && attempt.crate)
                {
                    itemDrop = Main.hardMode ? ModContent.ItemType<ScrapCrate>() : ModContent.ItemType<RustyCrate>();
                }
            }*/
        }
        #endregion

        public override void PostUpdateMiscEffects()
        {
            //Alright so uh determine fog
            /*float DesiredFog;
            if(Player.InModBiome<TheLakeDepths>()){
                DesiredFog=0f; 
            }
            else if(Player.InModBiome<TheShroudedMire>()&&Main.dayTime)
                DesiredFog = FogLantern ? 0.7f :1f;
            else if(Player.InModBiome<TheShroudedMire>()&&!Main.dayTime)
                DesiredFog = FogLantern ? 0.3f :0.6f;
            else
                DesiredFog=0f;

            if (FogProgress<DesiredFog)
                FogProgress += 0.05f;
            if (FogProgress>DesiredFog)
                FogProgress -= 0.05f;
            
            if (Main.netMode != NetmodeID.Server)
            {
                Filters.Scene["FogMist"].GetShader().UseProgress(FogProgress);
                Filters.Scene["FogMist"].GetShader().UseColor(Color.DarkGray);
                if (FogProgress > 0 && !Filters.Scene["FogMist"].IsInUse())
                    Filters.Scene.Activate("FogMist");
                else if (FogProgress <= 0 && Filters.Scene["FogMist"].IsInUse())
                    Filters.Scene.Deactivate("FogMist");

                Filters.Scene["FogMist"].GetShader().UseDirection(new Vector2(0.01f, 0.01f)); // also a multiplier for its timer 
                Filters.Scene["FogMist"].GetShader().UseIntensity(25); // the denisty
                Filters.Scene["FogMist"].GetShader().Shader.Parameters["uDirection2"].SetValue(new Vector2(0.025f,0.025f)); // the directoin of the fog's "Mask" effect, also a multiplier for its timer

            }*/

            if (Symbio)
            {
                int damage = 75;
                int hatchlingDamage = (int)Player.GetTotalDamage<SummonDamageClass>().ApplyTo(75); //(int)Player.GetBestClassDamage().ApplyTo(40);
                GiveBirth++;
                if (GiveBirth == 240)
                {
                    SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/Blurb"));
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<GlowingFungiScarf>())), Player.Center, new Vector2(0, 0), ModContent.ProjectileType<SymbioHatchling>(), damage, 0f, Player.whoAmI);
                    GiveBirth = 0;
                }
                if (Player.ownedProjectileCounts[ModContent.ProjectileType<SymbiosisAura>()] <= 0 && GiveBirth % 120 == 0)
                {
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<GlowingFungiScarf>())), Player.Center, new Vector2(0, 0), ModContent.ProjectileType<SymbiosisAura>(), damage, 0f, Player.whoAmI);
                }
            }
            if (EggPouch)
            {
                int damage = 75;
                EggBirth++;
                if (EggBirth >= 300)
                {
                    SoundEngine.PlaySound(SoundID.Item2);
                    Projectile.NewProjectile(Player.GetSource_Accessory(new Item(ModContent.ItemType<EggPouch>())), Player.Center, new Vector2(0, 0), ModContent.ProjectileType<FlyingSpider>(), damage, 0f, Player.whoAmI);
                    EggBirth = 0;
                }
            }
            if (ImpactTreads)
            {
                if (Player.velocity.Y >= 14.5f)
                {
                    ImpactSpeedReached = true;
                    ImpactReady = true;
                    Player.statDefense += 6;
                }
                //Start spawning flame dust and emit light upon reaching desired speed.
                //Enable ability to spawn impact projectile as well.
                if (ImpactSpeedReached)
                {
                    if (Main.rand.Next(4) < 3)
                    {
                        int dust = Dust.NewDust(Player.position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.Torch, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default(Color), 3.5f);
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 1.8f;
                        Main.dust[dust].velocity.Y -= 0.5f;
                        if (Main.rand.NextBool(4))
                        {
                            Main.dust[dust].noGravity = false;
                            Main.dust[dust].scale *= 0.5f;
                        }
                    }
                    Lighting.AddLight(Player.position, 0.3f, 0.2f, 0.2f);
                    if (Player.pulley || Player.mount.Active || Player.grappling[0] != -1 || Player.tongued || (Player.velocity.Y < 14.5f && Player.velocity.Y != 0f))
                    {
                        ImpactSpeedReached = false;
                        ImpactReady = false;
                    }
                }
            }
            if (Frocket)
            {
                if (Player.velocity.Y >= 14.5f)
                {
                    ImpactSpeedReached = true;
                    ImpactReady = true;
                    Player.statDefense += 6;
                }
                if (ImpactSpeedReached)
                {
                    if (Main.rand.Next(4) < 3)
                    {
                        int dust = Dust.NewDust(Player.position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.GlowingMushroom, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default(Color), 3.5f);
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 1.8f;
                        Main.dust[dust].velocity.Y -= 0.5f;
                        if (Main.rand.NextBool(4))
                        {
                            Main.dust[dust].noGravity = false;
                            Main.dust[dust].scale *= 0.5f;
                        }
                    }
                    Lighting.AddLight(Player.position, 0.1f, 0.2f, 0.3f);
                    if (Player.pulley || Player.mount.Active || Player.grappling[0] != -1 || Player.tongued || (Player.velocity.Y < 14.5f && Player.velocity.Y != 0f))
                    {
                        ImpactSpeedReached = false;
                        ImpactReady = false;
                    }
                }
            }
            if (hiveNugget)
            {
                //code to determine if an item has certain properties that classifies it as a weapon
                Item heldItem = Player.ActiveItem();
                bool dealsDamage = heldItem.damage > 0; //Weapon deals damage
                bool isChannelable = heldItem.channel; //Weapon has a button hold property like a holdout projectile, similar to as example, the Last Prism
                bool hasHitbox = heldItem.shoot > ProjectileID.None || !heldItem.noMelee; //Item either shoots a projectile or has a melee hitbox
                bool isPickaxe = heldItem.pick > 0; //Item has pickaxe power and thus is a pickaxe
                bool isAxe = heldItem.axe > 0; //Item has axe power and thus is an axe
                bool isHammer = heldItem.hammer > 0; //Item has hammer power and thus is a hammer
                bool isPlaceable = heldItem.createTile != -1; //Item places something down, like a block or furniture
                bool isNothing = heldItem.IsAir; //Current selected item bar slot is empty
                bool notAWeapon = /*isChannelable ||*/ isPickaxe || isAxe || isHammer || isPlaceable || isNothing; //Combined to determine that the selected item is not considered a weapon

                bool playerIsUsingWeapon = dealsDamage || hasHitbox || !notAWeapon;

                if (Player.itemAnimation > 0) //player is currently using an item
                {
                    if (!dealsDamage || !hasHitbox || notAWeapon)
                        if (Player.velocity.X == 0 || Player.velocity.Y == 0) //player isn't moving
                            playerIsUsingWeapon = false;
                        else if (Player.velocity.X != 0 || Player.velocity.Y != 0) //player is moving
                            playerIsUsingWeapon = true;

                }

                //Apply honey buff if the player is not moving and not using a weapon
                if (!playerIsUsingWeapon || Player.itemAnimation <= 0 && Player.velocity.X == 0 && Player.velocity.Y == 0)
                {
                    Player.AddBuff(BuffID.Honey, 1);
                    Main.buffNoTimeDisplay[BuffID.Honey] = true;
                }
            }
            if (DrakeMead)
            {
                DrakeMeadTicker += 0.25f;
                if (DrakeMeadTicker >= 1f)
                {
                    if (Main.myPlayer == Player.whoAmI)
                    {
                        for (int i = 0; i < Player.MaxBuffs; i++)
                        {
                            int buffID = Player.buffType[i];
                            if (Player.buffTime[i] > 2 && Main.debuff[Player.buffType[i]])
                                Player.buffTime[i]--;
                        }
                    }
                    DrakeMeadTicker = 0f;
                }
            }
            if (Player.wet && SailfishAdd)
            {
                Player.maxFallSpeed = 8f;
                Player.accRunSpeed *= 1.50f;
            }
            if (FlurryAdd)
            {
                Tile? floorTile = Player.GetFloorTile((int)(Player.Center.X / 16f), (int)(Player.Bottom.Y / 16f));
                if (floorTile != null && floorTile.Value.TileType == TileID.SnowBlock)
                {
                    Player.accRunSpeed *= 1.75f;
                    Player.runAcceleration *= 1.75f;
                }
            }
        }

        public override void OnExtraJumpStarted(ExtraJump jump, ref bool playSound)
        {
            //Spawn a fairy dust cloud when going into a double jump out of a fast run
            if (FairyAdd && WasFastRunning)
            {
                Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, new Vector2(0, 3), ModContent.ProjectileType<FairyDustCloud>(), 0, 0f, Player.whoAmI);
            }
        }

        public override void UpdateBadLifeRegen()
        {
            if (Blaze) //Blazing Suffering debuff
            {
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 36;
            }
            if (Madness) //Madness debuff
            {
                MadnessTimer++;
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
                Player.lifeRegenTime = 0;
                if (MadnessTimer >= 160)
                {
                    MadnessCringe += 5; //Increases the damage this debuff does
                    if (CalmMind)
                    {
                        MadnessCringe -= 5;
                        MadnessCringe += 2; //Reduces the damage immidietly and increases it again by a lower amount if the Calm Mind buff is currently active
                    }
                    MadnessTimer = 0; //resets the time until the next level
                }
                if (MadnessCringe >= 40) //If the damage level would go above 40, it gets reset to 20 instead
                {
                    MadnessCringe = 40; //Maximum damage the debuff can do
                }
                Player.lifeRegen -= MadnessCringe;
            }
            if (!Madness)
            {
                MadnessTimer = 0;
                MadnessCringe = 0; //Resets the damage level of the debuff if it runs out
            }
            if (DrakePoison) //Drakeblood Poison debuff
            {
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
                Player.lifeRegen -= 16;
            }
            //Disable life regeneration during Potion Sickness as part of the Heart of the Monarch's tradeoff
            if (MonarchHeart && Player.HasBuff(BuffID.PotionSickness))
            {
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
            }
            if (TidalPull) //Tidal Pull debuff
            {
                if (Player.lifeRegen > 0)
                {
                    Player.lifeRegen = 0;
                }
                Player.lifeRegenTime = 0;
                Player.lifeRegen -= 30;
            }
        }

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (Madness && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.MultidimensionMod.DeathMessages.Madness", Player.name));
            if (MonarchHeart && damage == 10.0 && hitDirection == 0 && damageSource.SourceOtherIndex == 8)
                damageSource = PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.MultidimensionMod.DeathMessages.MonarchHeart", Player.name));
            return true;
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            //Change player eye color depending on eye accessory worn
            if (EyesShouldChange)
            {
                if (HunterEye)
                {
                    drawInfo.colorEyes = new Color(124, 9, 29);
                }
                if (ExplorerEye)
                {
                    drawInfo.colorEyes = new Color(147, 164, 216);
                }
                if (DesireEye)
                {
                    drawInfo.colorEyes = new Color(232, 183, 34);
                }
                if (NightEye)
                {
                    drawInfo.colorEyes = new Color(1, 193, 92);
                }
                if (FisherEye)
                {
                    drawInfo.colorEyes = new Color(21, 21, 21);
                }
                if (PureEye)
                {
                    drawInfo.colorEyes = new Color(247, 118, 168);
                }
                if (OmniAllSee)
                {
                    drawInfo.colorEyes = new Color(101, 6, 112);
                }
            }
        }

        public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            if (Blaze)
            {
                if (Main.rand.Next(4) < 3)
                {
                    int dust = Dust.NewDust(Player.position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.CrimsonTorch, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default(Color), 3.5f);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                    if (Main.rand.NextBool(4))
                    {
                        Main.dust[dust].noGravity = false;
                        Main.dust[dust].scale *= 0.5f;
                    }
                }
                Lighting.AddLight(Player.position, 0.1f, 0.2f, 0.7f);
            }
            if (TidalPull)
            {
                if (Main.rand.Next(4) < 3)
                {
                    int dust = Dust.NewDust(Player.position - new Vector2(2f, 2f), Player.width + 4, Player.height + 4, DustID.Water, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, default(Color), 3.5f);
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
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (StarvingLarva)
            {
                if (target.life > 0)
                {
                    return;
                }
                Player.Heal(5); //Heals the player for 5 HP if an enemy dies from a melee attack
            }
            if (SinnerSet && item.CountsAsClass(DamageClass.Magic))
            {
                target.AddBuff(BuffID.Frostburn, 120);
            }
            if (MushiumSet && !IndigoMode && Player.HasBuff(ModContent.BuffType<LightStarved>()) && target.type != NPCID.TargetDummy)
            {
                Player.AddBuff(BuffID.RapidHealing, 180);
            }
            if (AlchLicense)
            {
                target.GetGlobalNPC<MDGlobalNPC>().DebuffTimeSetter(target, Player, 600);
            }
        }

        public override void OnHitNPCWithProj(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            Item item = Player.HeldItem;
            int useTimeSub = item.useTime / 2;
            if (StarvingLarva)
            {
                if (target.life > 0)
                {
                    return;
                }
                Player.Heal(5); //Heals the player for 5 HP if an enemy dies from a projectile
            }
            if (SinnerSet && projectile.CountsAsClass(DamageClass.Magic))
            {
                target.AddBuff(BuffID.Frostburn, 120);
            }
            if (MushiumSet && !IndigoMode && Player.HasBuff(ModContent.BuffType<LightStarved>()) && !projectile.npcProj && !projectile.trap && target.type != NPCID.TargetDummy)
            {
                Player.AddBuff(BuffID.RapidHealing, 180);
            }
            if (DesertNeck)
            {
                //Accumulate 10 soulflame charges if a magic damage projectile hits an enemy
                if (projectile.DamageType == DamageClass.Magic && MagicHitCooldown == 0)
                {
                    SoulflameCharge += 10;
                    MagicHitCooldown = 60;
                }
            }
            Player player = Main.player[projectile.owner];
            if (AlchLicense)
            {
                target.GetGlobalNPC<MDGlobalNPC>().DebuffTimeSetter(target, player, 600);
            }
        }

        public override void ModifyHitByProjectile(Projectile projectile, ref Player.HurtModifiers modifiers)
        {
            if (ALLists.ReflectionExceptions.TrueForAll(x => projectile.type != x) && projectile.active && !projectile.friendly && projectile.hostile && projectile.damage > 0)
            {
                if (SkulkerShell)
                {
                    if (Main.rand.NextBool(10))
                    {
                        projectile.hostile = false;
                        projectile.friendly = true;
                        projectile.velocity *= -0.5f;
                        projectile.extraUpdates += 1;
                        projectile.penetrate = 1;
                        modifiers.FinalDamage = modifiers.SourceDamage / 2;
                        SoundEngine.PlaySound(SoundID.Item150, Player.position);
                        return;
                    }
                }
                if (BerryReflection)
                {
                    if (Main.rand.NextBool(5))
                    {
                        projectile.hostile = false;
                        projectile.friendly = true;
                        projectile.velocity *= -0.5f;
                        projectile.extraUpdates += 1;
                        projectile.penetrate = 1;
                        projectile.damage /= 3;
                        SoundEngine.PlaySound(SoundID.Item150, Player.position);
                        return;
                    }
                }
            }
            if (TidalPull)
            {
                modifiers.Knockback *= 1.25f;
            }
            if (MeatballProjResist)
            {
                modifiers.FinalDamage *= 0.90f;
            }
            if (SpineKBResist)
            {
                modifiers.Knockback *= 0.50f;
            }
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            for (int n = 0; n < 3; n++)
            {
                if (AstralEye)
                {
                    int boulderDamage = (int)Player.GetBestClassDamage().ApplyTo(40);
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-5, -3)), ModContent.ProjectileType<DefensiveParticle>(), boulderDamage, 0f, Player.whoAmI, n, 3);
                }
                if (CreationMedallionP)
                {
                    int starDamage = (int)Player.GetBestClassDamage().ApplyTo(100);
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-5, -3)), ModContent.ProjectileType<DefensiveParticleA>(), starDamage, 0f, Player.whoAmI, n, 3);
                }
            }
            if (SpineKBResist)
            {
                modifiers.Knockback *= 0.50f;
            }
        }

        public override void GetHealLife(Item item, bool quickHeal, ref int healValue)
        {
            if (item.type == ItemID.Mushroom && Healthy)
            {
                healValue = 40; //Makes Mushrooms heal more HP when the Healthy Cap accessory is equipped
            }
            else if (item.type == ItemID.Mushroom && HoneyHealthy)
            {
                healValue = 100; //Makes Mushrooms heal more HP when the Honey Mushroom accessory is equipped
            }
            if (CrippledHealing)
            {
                healValue = (int)(healValue * 0.50f);
            }
            if (MonarchHeart)
            {
                healValue = (int)(healValue * 0.75f);
            }
        }

        public override void OnHitByProjectile(Projectile projectile, Player.HurtInfo hurtinfo)
        {
            if (Probe)
            {
                if (Main.myPlayer == Player.whoAmI && Player.ownedProjectileCounts[ModContent.ProjectileType<FriendlyProbe>()] < 2)
                {
                    int probeDamage = (int)Player.GetBestClassDamage().ApplyTo(20);
                    Item item = DiggerEngine;
                    Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-5, -3)), ModContent.ProjectileType<FriendlyProbe>(), probeDamage, 0f, Player.whoAmI);
                }
            }
            if (starBless)
            {
                Item item = DivineStarBlessing;
                var source = Player.GetSource_Accessory(item);
                for (int n = 0; n < 3; n++)
                {
                    int modeDependantDamage = 120;
                    if (Main.expertMode)
                    {
                        modeDependantDamage = 180;
                    }
                    else if (Main.masterMode)
                    {
                        modeDependantDamage = 230;
                    }

                    int starDamage = (int)Player.GetBestClassDamage().ApplyTo(modeDependantDamage);

                    Projectile theStar = MDHelper.ProjectileRain(source, Player.Center, 350f, 50f, 550f, 650f, 24f, ProjectileID.StarVeilStar, starDamage, 3f, Player.whoAmI);
                    if (theStar.whoAmI.WithinBounds(Main.maxProjectiles))
                    {
                        theStar.DamageType = DamageClass.Generic;
                        theStar.ArmorPenetration = 30;
                        theStar.usesLocalNPCImmunity = true;
                        theStar.localNPCHitCooldown = 7;
                    }
                }
            }
            if (CreationMedallionP)
            {
                Item item = CreationMedaillon;
                var source = Player.GetSource_Accessory(item);
                for (int n = 0; n < 3; n++)
                {
                    int modeDependantDamage = 180;
                    if (Main.expertMode)
                    {
                        modeDependantDamage = 250;
                    }
                    else if (Main.masterMode)
                    {
                        modeDependantDamage = 300;
                    }

                    int starDamage = (int)Player.GetBestClassDamage().ApplyTo(modeDependantDamage);

                    Projectile theStar = MDHelper.ProjectileRain(source, Player.Center, 350f, 50f, 550f, 650f, 24f, ProjectileID.StarVeilStar, starDamage, 3f, Player.whoAmI);
                    if (theStar.whoAmI.WithinBounds(Main.maxProjectiles))
                    {
                        theStar.DamageType = DamageClass.Generic;
                        theStar.ArmorPenetration = 30;
                        theStar.usesLocalNPCImmunity = true;
                        theStar.localNPCHitCooldown = 7;
                    }
                }
            }
            if (AngelBelt)
            {
                Player.wingTime += 100;
            }
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (DragonsGuard)
            {
                npc.AddBuff(BuffID.OnFire, 180);
            }
            if (SpiderNecklace)
            {
                //Spawn 5 flying spiders when hit by an enemy
                for (int i = 0; i < 5; i++)
                {
                    int spiderDamage = (int)Player.GetBestClassDamage().ApplyTo(16);
                    Projectile bee = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), Player.Center, new Vector2(2, 2).RotatedByRandom(100) * Main.rand.NextFloat(0.5f, 1.2f), ModContent.ProjectileType<FlyingSpider>(), spiderDamage, 0f, Player.whoAmI, 0, 0, 2);
                }
                Player.AddBuff(BuffID.Honey, 600);
            }
            if (Probe)
            {
                if (Main.myPlayer == Player.whoAmI && Player.ownedProjectileCounts[ModContent.ProjectileType<FriendlyProbe>()] < 4)
                {
                    int probeDamage = (int)Player.GetBestClassDamage().ApplyTo(40);
                    Item item = DiggerEngine;
                    Projectile.NewProjectile(Player.GetSource_Accessory(item), Player.Center, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-5, -3)), ModContent.ProjectileType<FriendlyProbe>(), probeDamage, 0f, Player.whoAmI);
                }
            }
            if (DrakeShield && Player.ownedProjectileCounts[ModContent.ProjectileType<FrostScaleProj>()] < 8)
            {
                if (Main.myPlayer == Player.whoAmI)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        int scaleDamage = (int)Player.GetBestClassDamage().ApplyTo(10);
                        Item item = DrakescaleShield;
                        Projectile.NewProjectile(Player.GetSource_Accessory(item), Player.Center, new Vector2(Main.rand.Next(-11, 11) * .25f, -7 * .75f), ModContent.ProjectileType<FrostScaleProj>(), scaleDamage, 0f, Player.whoAmI);
                    }
                }
            }
            if (starBless)
            {
                Item item = DivineStarBlessing;
                var source = Player.GetSource_Accessory(item);
                for (int n = 0; n < 3; n++)
                {
                    int modeDependantDamage = 120;
                    if (Main.expertMode)
                    {
                        modeDependantDamage = 180;
                    }
                    else if (Main.masterMode)
                    {
                        modeDependantDamage = 230;
                    }

                    int starDamage = (int)Player.GetBestClassDamage().ApplyTo(modeDependantDamage);

                    Projectile theStar = MDHelper.ProjectileRain(source, Player.Center, 350f, 50f, 550f, 650f, 24f, ProjectileID.StarVeilStar, starDamage, 3f, Player.whoAmI);
                    if (theStar.whoAmI.WithinBounds(Main.maxProjectiles))
                    {
                        theStar.DamageType = DamageClass.Generic;
                        theStar.ArmorPenetration = 30;
                        theStar.usesLocalNPCImmunity = true;
                        theStar.localNPCHitCooldown = 7;
                    }
                }
            }
            if (CreationMedallionP)
            {
                Item item = CreationMedaillon;
                var source = Player.GetSource_Accessory(item);
                for (int n = 0; n < 3; n++)
                {
                    int modeDependantDamage = 180;
                    if (Main.expertMode)
                    {
                        modeDependantDamage = 250;
                    }
                    else if (Main.masterMode)
                    {
                        modeDependantDamage = 300;
                    }

                    int starDamage = (int)Player.GetBestClassDamage().ApplyTo(modeDependantDamage);

                    Projectile theStar = MDHelper.ProjectileRain(source, Player.Center, 350f, 50f, 550f, 650f, 24f, ProjectileID.StarVeilStar, starDamage, 3f, Player.whoAmI);
                    if (theStar.whoAmI.WithinBounds(Main.maxProjectiles))
                    {
                        theStar.DamageType = DamageClass.Generic;
                        theStar.ArmorPenetration = 30;
                        theStar.usesLocalNPCImmunity = true;
                        theStar.localNPCHitCooldown = 7;
                    }
                }
            }
            if (AngelBelt)
            {
                Player.wingTime += 150;
            }
        }

        public override void PostHurt(Player.HurtInfo info)
        {
            if (MonarchHeart)
            {
                if (Player.HasBuff(BuffID.PotionSickness))
                {
                    delayedHealValue += info.Damage; //Collects damage done to the player
                    firstTickHeal = 0;
                }
            }
            #region Eye accessory debuffs
            //Gives the player certain debuffs and plays a sound if they get hit while wearing an eye accessory
            if (this.HunterEye)
            {
                if (Main.rand.NextBool(8))
                {
                    Item item = EyeoftheHunter;
                    Player.AddBuff(BuffID.Weak, 480);
                    SoundEngine.PlaySound(SoundID.DD2_BetsyDeath, Player.position);
                }
            }
            if (this.DesireEye)
            {
                if (Main.rand.NextBool(8))
                {
                    Item item = EyeofDesire;
                    Player.AddBuff(BuffID.Cursed, 480);
                    SoundEngine.PlaySound(SoundID.DD2_BetsyDeath, Player.position);
                }
            }
            if (this.ExplorerEye)
            {
                if (Main.rand.NextBool(8))
                {
                    Item item = EyeoftheExplorer;
                    Player.AddBuff(BuffID.Slow, 480);
                    SoundEngine.PlaySound(SoundID.DD2_BetsyDeath, Player.position);
                }
            }
            if (this.NightEye)
            {
                if (Main.rand.NextBool(8))
                {
                    Item item = EyeoftheNightwalker;
                    Player.AddBuff(BuffID.Blackout, 480);
                    SoundEngine.PlaySound(SoundID.DD2_BetsyDeath, Player.position);
                }
            }
            #endregion
        }

        public override void PostUpdateRunSpeeds()
        {
            if (GPepperSpeed)
            {
                Player.runAcceleration *= 1.15f;
                Player.maxRunSpeed *= 1.20f;
            }
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            int sentry = ModContent.ProjectileType<NeroConstruct>();
            if (MDKeybinds.ArmorAbility.JustPressed && NeroSet)
            {
                Vector2 velocity = new Vector2(0, 0);
                IEntitySource source = Player.GetSource_Misc("Nero Set");
                Projectile.NewProjectile(source, Main.MouseWorld, velocity, sentry, 75, 0f, Player.whoAmI);
                SoundEngine.PlaySound(SoundID.DD2_DefenseTowerSpawn, Player.Center);
            }
            if (MDKeybinds.ArmorAbility.JustPressed && MushiumSet && !IndigoMode && !Player.HasBuff(ModContent.BuffType<SwapExhaustion>()))
            {
                IndigoMode = true;
                Player.AddBuff(ModContent.BuffType<SwapExhaustion>(), 1800);
                Player.AddBuff(ModContent.BuffType<LightOverload>(), 300);
                SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/RoyalRadianceScream"), Player.position);
                for (int m = 0; m < 20; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(Player.Center.X - 1, Player.Center.Y - 1), 2, 2, DustID.GlowingMushroom, 0f, 0f, 100, Color.White, 1.6f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(12f, 0f), m / (float)20 * 6.28f);
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
            }
            else if (MDKeybinds.ArmorAbility.JustPressed && MushiumSet && IndigoMode && !Player.HasBuff(ModContent.BuffType<SwapExhaustion>()))
            {
                IndigoMode = false;
                Player.statLife += 10;
                Player.HealEffect(10);
                Player.AddBuff(ModContent.BuffType<SwapExhaustion>(), 1800);
                Player.AddBuff(ModContent.BuffType<LightStarved>(), 300);
                SoundEngine.PlaySound(new("MultidimensionMod/Sounds/Custom/RoyalRadianceScream"), Player.position);
                for (int m = 0; m < 20; m++)
                {
                    int dustID = Dust.NewDust(new Vector2(Player.Center.X - 1, Player.Center.Y - 1), 2, 2, ModContent.DustType<MushroomDust>(), 0f, 0f, 100, Color.White, 1.6f);
                    Main.dust[dustID].velocity = BaseUtility.RotateVector(default, new Vector2(12f, 0f), m / (float)20 * 6.28f);
                    Main.dust[dustID].noLight = false;
                    Main.dust[dustID].noGravity = true;
                }
            }
        }

        public void UpdateStarvingLarvaBuffUpgrade()
        {
            //Upgrade food buffs to a higher tier upon being received
            if (StarvingLarva)
            {
                int oldBuff = -1;
                int newBuff = -1;

                if (Player.HasBuff(BuffID.WellFed))
                {
                    oldBuff = BuffID.WellFed;
                    newBuff = BuffID.WellFed2;
                }
                else if (Player.HasBuff(BuffID.WellFed2))
                {
                    oldBuff = BuffID.WellFed2;
                    newBuff = BuffID.WellFed3;
                }
                else if (Player.HasBuff(BuffID.WellFed3))
                {
                    oldBuff = BuffID.WellFed3;
                    newBuff = ModContent.BuffType<WellFed4>();
                }

                //No food buff active, don't do anything
                if (oldBuff == -1)
                {
                    FoodBuffUpgradedByStarvingLarva = false;
                    LastFoodBuffType = -1;
                    return;
                }

                if (oldBuff != LastFoodBuffType)
                {
                    FoodBuffUpgradedByStarvingLarva = false;
                    LastFoodBuffType = oldBuff;
                }

                //Prevent repeated upgrading
                if (FoodBuffUpgradedByStarvingLarva)
                    return;

                int index = Player.FindBuffIndex(oldBuff);

                if (index == -1)
                    return;

                int time = Player.buffTime[index];

                //Clear the received buff to give a higher tier one
                Player.ClearBuff(oldBuff);
                Player.AddBuff(newBuff, time);

                FoodBuffUpgradedByStarvingLarva = true;
                LastFoodBuffType = newBuff;
            }
        }

        public void SetCameraFocus(Vector2 target, float speed = 0.08f)
        {
            if (!CameraFocusActive && !CameraReturning)
                CameraPosition = Main.screenPosition;

            CameraFocusActive = true;
            CameraReturning = false;

            CameraFocusTarget = target;
            CameraFocusSpeed = MathHelper.Clamp(speed, 0.001f, 1f);
        }

        public void ResetCameraFocus()
        {
            CameraFocusActive = false;
            CameraReturning = true;
        }

        public void StartScreenShake(float intensity, int duration)
        {
            ScreenShakeIntensity = Math.Max(ScreenShakeIntensity, intensity);
            ScreenShakeTime = Math.Max(ScreenShakeTime, duration);
        }

        public override void ModifyScreenPosition()
        {
            if (!CameraFocusActive && !CameraReturning)
                return;

            Vector2 targetPosition = CameraFocusActive
                ? CameraFocusTarget
                : Player.Center;

            Vector2 desiredScreenPosition = targetPosition -
                new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);

            CameraPosition = Vector2.Lerp(
                CameraPosition,
                desiredScreenPosition,
                CameraFocusSpeed
            );

            Main.screenPosition = CameraPosition;

            if (CameraReturning &&
                Vector2.DistanceSquared(CameraPosition, desiredScreenPosition) < 4f)
            {
                CameraReturning = false;
            }

            if (ScreenShakeTime > 0)
            {
                Vector2 shakeOffset = Main.rand.NextVector2Circular(
                    ScreenShakeIntensity,
                    ScreenShakeIntensity
                );

                Main.screenPosition += shakeOffset;

                ScreenShakeTime--;
                ScreenShakeIntensity *= 0.96f;
            }
            else
            {
                ScreenShakeIntensity = 0f;
            }
        }
    }
}