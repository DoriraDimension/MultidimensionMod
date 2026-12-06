using MultidimensionMod.Common.ItemDropRules.DropConditions;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Bags;
using MultidimensionMod.Items.Materials;
using MultidimensionMod.Items.Permabuffs;
using MultidimensionMod.Items.Pets;
using MultidimensionMod.Items.Placeables;
using MultidimensionMod.Items.Potions;
using MultidimensionMod.Items.Potions.Food;
using MultidimensionMod.Items.Souls;
using MultidimensionMod.Items.Vanity;
using MultidimensionMod.Items.Weapons.Magic.Others;
using MultidimensionMod.Items.Weapons.Magic.Staffs;
using MultidimensionMod.Items.Weapons.Magic.Tomes;
using MultidimensionMod.Items.Weapons.Melee.Swords;
using MultidimensionMod.Items.Weapons.Ranged.Guns;
using MultidimensionMod.Items.Weapons.Ranged.Others;
using MultidimensionMod.Items.Weapons.Ranged.RocketLaunchers;
using MultidimensionMod.Items.Weapons.Summon;
using MultidimensionMod.Items.Weapons.Summon.Minions;
using MultidimensionMod.Items.Weapons.Typeless;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace MultidimensionMod.Common.Globals.NPCs
{
    class Drops : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC NPC, NPCLoot npcLoot)
        {
            if (!(NPC.type == NPCID.BurningSphere) || !(NPC.type == NPCID.ChaosBall) || !(NPC.type == NPCID.WaterSphere) || !(NPC.type == NPCID.DetonatingBubble) || !(NPC.type == NPCID.ForceBubble) || 
                !(NPC.type == NPCID.DeadlySphere) || !(NPC.type == NPCID.SolarFlare) || !(NPC.type == NPCID.SolarGoop) || !(NPC.type == NPCID.AncientLight) || !(NPC.type == NPCID.AncientDoom) || 
                !(NPC.type == NPCID.WindyBalloon) || !(NPC.type == NPCID.ChaosBallTim) || !(NPC.type == NPCID.VileSpit) || !(NPC.type == NPCID.VileSpitEaterOfWorlds))
            {
                npcLoot.Add(ItemDropRule.ByCondition(new DimensiumCondition(), ModContent.ItemType<Dimensium>(), 100));
            }

            if (NPC.type == NPCID.KingSlime)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.KingSlimePetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedKingSlimeCondition(), ModContent.ItemType<KingSlimeSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.EyeofCthulhu)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.EyeOfCthulhuPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedEyeCondition(), ModContent.ItemType<EyeSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if ((NPC.type == NPCID.DemonEye) || (NPC.type == NPCID.DemonEye2) || (NPC.type == NPCID.PurpleEye) || (NPC.type == NPCID.PurpleEye2) || (NPC.type == NPCID.GreenEye) || 
                (NPC.type == NPCID.GreenEye2) || (NPC.type == NPCID.DialatedEye) || (NPC.type == NPCID.DialatedEye2) || (NPC.type == NPCID.CataractEye) || (NPC.type == NPCID.CataractEye2) || 
                (NPC.type == NPCID.SleepyEye) || (NPC.type == NPCID.SleepyEye2) || (NPC.type == NPCID.DemonEyeOwl) || (NPC.type == NPCID.DemonEyeSpaceship))
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeoftheNightwalker>(), 30));
            }

            if (NPC.type == NPCID.ServantofCthulhu)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeoftheNightwalker>(), 100));
            }

            if (System.Array.IndexOf(new int[] { NPCID.EaterofWorldsBody, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsTail }, NPC.type) > -1)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.LegacyHack_IsABoss());
                LeadingConditionRule leadingConditionRule2 = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(leadingConditionRule2.OnSuccess(ItemDropRule.Common(ItemID.EaterOfWorldsPetItem, 10)));
                leadingConditionRule.OnSuccess(ItemDropRule.ByCondition(new NotDownedEaterCondition(), ModContent.ItemType<WormSoul>()));
                npcLoot.Add(leadingConditionRule);
                npcLoot.Add(leadingConditionRule2);
            }

            if (NPC.type == NPCID.BrainofCthulhu)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.BrainOfCthulhuPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedBrainCondition(), ModContent.ItemType<BrainSoul>()));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Comprehension>(), 5));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.QueenBee)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.QueenBeePetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedBeeCondition(), ModContent.ItemType<BeeSoul>()));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TerrorNest>(), 10));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.SkeletronHead)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.SkeletronPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ItemID.BoneKey, 10000));
                npcLoot.Add(ItemDropRule.Common(ItemID.Bone, 1, 25, 35));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedSkeletonCondition(), ModContent.ItemType<SkeletonSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Deerclops)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.DeerclopsPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedDeerCondition(), ModContent.ItemType<DeerSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.WallofFlesh)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.FleshBlock, 1, 40, 50));
                npcLoot.Add(ItemDropRule.ByCondition(new IsNotHardmode(), ModContent.ItemType<WallSoul>()));
            }

            if (NPC.type == NPCID.QueenSlimeBoss)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.QueenSlimePetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedQSlimeCondition(), ModContent.ItemType<WomanSlimeSoul>()));
                npcLoot.Add(ItemDropRule.Common(ItemID.PinkGel, 1, 10, 25));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Retinazer || NPC.type == NPCID.Spazmatism)
            {
                LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.MissingTwin());
                LeadingConditionRule leadingConditionRule2 = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(leadingConditionRule2.OnSuccess(ItemDropRule.Common(ItemID.TwinsPetItem, 10)));
                leadingConditionRule.OnSuccess(ItemDropRule.ByCondition(new NotDownedTwinsCondition(), ModContent.ItemType<TwinSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.TheDestroyer)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.DestroyerPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedWormCondition(), ModContent.ItemType<MetalWormSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.SkeletronPrime)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.SkeletronPrimePetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedPrimeCondition(), ModContent.ItemType<PrimeSoul>(), 4));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Plantera)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.PlanteraPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedPlantCondition(), ModContent.ItemType<PlantSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Golem)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.GolemPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedGolemCondition(), ModContent.ItemType<GolemSoul>()));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<IdolMask>(), 3));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.HallowBoss) //Empress
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.FairyQueenPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Prismatine>(), 1, 10, 15));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedEmpressCondition(), ModContent.ItemType<EmpressSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.DukeFishron)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.DukeFishronPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TidalQuartz>(), 1, 10, 15));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedDukeCondition(), ModContent.ItemType<DukeSoul>()));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OldSeaCrown>(), 20));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.CultistBoss)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.LunaticCultistPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedCultCondition(), ModContent.ItemType<CultistSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.MoonLordCore)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.MoonLordPetItem, 10));
                npcLoot.Add(ItemDropRule.ByCondition(new NotDownedMoonCondition(), ModContent.ItemType<MoonSoul>()));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.MartianSaucerCore)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.MartianPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ItemID.CompanionCube, 30));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Penguin)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.Fish, 40));
            }

            if (NPC.type == NPCID.FlyingFish)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.ZephyrFish, 45));
            }

            if (NPC.type == NPCID.ZombieEskimo)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.HandWarmer, 40));
            }

            if (NPC.type == NPCID.UmbrellaSlime)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.Umbrella, 40));
            }

            if (NPC.type == NPCID.SantaNK1)
            {
                npcLoot.Add(ItemDropRule.OneFromOptions(1, ItemID.BluePresent, ItemID.YellowPresent, ItemID.GreenPresent));
            }

            if (NPC.type == NPCID.Pumpking)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.PumpkingPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ItemID.GoodieBag, 1, 1, 3));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.IceQueen)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.IceQueenPetItem, 10));
                npcLoot.Add(ItemDropRule.Common(ItemID.BluePresent, 1, 1, 3));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Everscream)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.EverscreamPetItem, 10));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.MourningWood)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.GoodieBag, 2));
            }

            if (NPC.type == NPCID.DD2OgreT2 || NPC.type == NPCID.DD2OgreT3)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.DD2OgrePetItem, 10));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.DD2Betsy)
            {
                LeadingConditionRule leadingConditionRule = new(new Conditions.NotMasterMode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ItemID.DD2BetsyPetItem, 10));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.GreenSlime)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Rambam>(), 100000));
            }

            if (NPC.type == NPCID.CursedSkull)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AncientDragonSkull>(), 20));
            }

            if ((NPC.type == NPCID.CaveBat) || (NPC.type == NPCID.GiantBat))
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeoftheExplorer>(), 30));
            }

            if ((NPC.type == NPCID.EaterofSouls) || (NPC.type == NPCID.LittleEater) || (NPC.type == NPCID.BigEater) || 
                (NPC.type == NPCID.Crimera) || (NPC.type == NPCID.LittleCrimera) || (NPC.type == NPCID.BigCrimera))
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeoftheHunter>(), 20));
            }

            if (NPC.type == NPCID.GoblinThief)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeofDesire>(), 20));
            }
            if (NPC.type == NPCID.GoblinSorcerer)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadowPearl>(), 10, 1, 2));
            }
            if (NPC.type == NPCID.GoblinSummoner)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadowPearl>(), 1, 5, 8));
            }

            if ((NPC.type == NPCID.WallCreeper) || (NPC.type == NPCID.WallCreeperWall) || (NPC.type == NPCID.BlackRecluse) || (NPC.type == NPCID.BlackRecluseWall) 
                || (NPC.type == NPCID.JungleCreeper) || (NPC.type == NPCID.JungleCreeperWall) || (NPC.type == NPCID.BloodCrawler) || (NPC.type == NPCID.BloodCrawlerWall))
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EggPouch>(), 20));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpooderLexicon>(), 50));
            }

            if (NPC.type == NPCID.Demon)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.CrystalShard, 10000));
            }

            if (NPC.type == NPCID.Vulture)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<DesertEagle>(), 20));
            }

            if (NPC.type == NPCID.BoneSerpentHead || NPC.type == NPCID.BigPantlessSkeleton || NPC.type == NPCID.SmallPantlessSkeleton || NPC.type == NPCID.PantlessSkeleton || 
                NPC.type == NPCID.BigMisassembledSkeleton || NPC.type == NPCID.SmallMisassembledSkeleton || NPC.type == NPCID.MisassembledSkeleton || NPC.type == NPCID.BigSkeleton || 
                NPC.type == NPCID.SmallSkeleton || NPC.type == NPCID.Skeleton || NPC.type == NPCID.Skeleton || NPC.type == NPCID.BigHeadacheSkeleton || NPC.type == NPCID.SmallHeadacheSkeleton || NPC.type == NPCID.HeadacheSkeleton)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new DownedSkeletronCondition(), ItemID.Bone, 1, 3, 6));
            }

            if (NPC.type == NPCID.BigMimicHallow)
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.LightShard, 1, 1, 2));
            }

            if ((NPC.type == NPCID.BigMimicCrimson) || (NPC.type == NPCID.BigMimicCorruption))
            {
                npcLoot.Add(ItemDropRule.Common(ItemID.DarkShard, 1, 1, 2));
            }

            if (NPC.type == NPCID.Harpy || NPC.type == NPCID.WyvernHead)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new DownedMoonLordCondition(), ModContent.ItemType<MoonGeode>(), 8));
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<KFC>(), 100));
            }

            if (NPC.type == NPCID.SpikedJungleSlime)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StinkyPaste>(), 12));
            }

            if (NPC.type == NPCID.UndeadViking || NPC.type == NPCID.ArmoredViking)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<VikingRelic>(), 1, 2, 3));
            }

            if (NPC.type == NPCID.DarkCaster)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Cursemark>(), 50));
            }

            if (NPC.type == NPCID.SeekerHead)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarvingLarva>(), 25));
            }

            if (NPC.type == NPCID.Corruptor)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RotSpit>(), 25));
            }

            if (NPC.type == NPCID.Drippler)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Watchers>(), 40));
            }

            if (NPC.type == NPCID.FireImp)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ImpBag>(), 100));
            }

            if (NPC.type == NPCID.BloodZombie)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BloodyMary>(), 100));
            }

            if (NPC.type == NPCID.Crab)
            {
                LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.IsHardmode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<YtriumStaff>(), 20));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.ZombieMerman || NPC.type == NPCID.EyeballFlyingFish)
            {
                LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.IsHardmode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AdvancedFishingLicense>(), 20));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.BloodEelHead || NPC.type == NPCID.GoblinShark)
            {
                LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.IsHardmode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AdvancedFishingLicense>(), 5));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.BloodNautilus)
            {
                LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.IsHardmode());
                leadingConditionRule.OnSuccess(ItemDropRule.Common(ModContent.ItemType<AdvancedFishingLicense>(), 1));
                npcLoot.Add(leadingConditionRule);
            }

            if (NPC.type == NPCID.Shark)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeoftheFisher>(), 30));
            }

            if (NPC.type == NPCID.AngryBones || NPC.type == NPCID.ShortBones || NPC.type == NPCID.BigBoned || NPC.type == NPCID.AngryBonesBig
                 || NPC.type == NPCID.AngryBonesBigMuscle || NPC.type == NPCID.AngryBonesBigHelmet || NPC.type == NPCID.BlueArmoredBones || NPC.type == NPCID.BlueArmoredBonesMace
                  || NPC.type == NPCID.BlueArmoredBonesNoPants || NPC.type == NPCID.BlueArmoredBonesSword || NPC.type == NPCID.RustyArmoredBonesAxe || NPC.type == NPCID.RustyArmoredBonesFlail
                   || NPC.type == NPCID.RustyArmoredBonesSword || NPC.type == NPCID.RustyArmoredBonesSwordNoArmor || NPC.type == NPCID.HellArmoredBones || NPC.type == NPCID.HellArmoredBonesSpikeShield
                    || NPC.type == NPCID.HellArmoredBonesMace || NPC.type == NPCID.HellArmoredBonesSword)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EyeofthePurifier>(), 120));
            }

            if (NPC.type == NPCID.WyvernHead)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WyvernMilk>(), 10));
            }

            if (NPC.type == NPCID.FaceMonster)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<JimmySkull>(), 100));
            }
        }
    }
}
