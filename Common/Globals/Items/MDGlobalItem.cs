using MultidimensionMod.Items;
using MultidimensionMod.Items.Placeables.Banners;
using MultidimensionMod.Items.Pets;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using MultidimensionMod.Utilities;
using MultidimensionMod.Base;
using MultidimensionMod.Items.Permabuffs;
using MultidimensionMod.Common.Players;
using MultidimensionMod.Items.Accessories;
using MultidimensionMod.Items.Fishing;
using System.Linq;
using Terraria.GameContent.ItemDropRules;
//using MultidimensionMod.Items.Placeables.Biomes.Mire;
using MultidimensionMod.Items.Placeables.Biomes.FrozenUnderworld;
using MultidimensionMod.Items.Tools.Misc;
//using MultidimensionMod.Items.Placeables.Biomes.Inferno;

namespace MultidimensionMod.Common.Globals.Items
{
	public class MDGlobalItem : GlobalItem
	{
        public override bool InstancePerEntity => true;
        public bool hasShimmerTransmutation;

		public override void SetStaticDefaults()
        {
            //Makes these items shimmer into another item (They will no longer decraft if previously possible in vanilla)
            ItemID.Sets.ShimmerTransformToItem[ItemID.FallenStar] = ModContent.ItemType<Cassiopeia>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.IceSlimeBanner] = ModContent.ItemType<FrostburnSlimeBanner>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.MagicMirror] = ModContent.ItemType<MirrorOfOrigin>();
            #region Shimmerproof Fishing Hook
            ItemID.Sets.ShimmerTransformToItem[ItemID.AmanitaFungifin] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Angelfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Batfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.BloodyManowar] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Bonefish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.BumblebeeTuna] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Bunnyfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.CapnTunabeard] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Catfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Cloudfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Clownfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Cursedfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.DemonicHellfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Derpfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Dirtfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.DynamiteFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.EaterofPlankton] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.FallenStarfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Fishotron] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Fishron] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.GuideVoodooFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Harpyfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Hungerfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Ichorfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.InfectedScabbardfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Jewelfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.MirageFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Mudfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.MutantFlinxfin] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Pengfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Pixiefish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.ScarabFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.ScorpioFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Slimefish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Spiderfish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.TheFishofCthulu] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.TropicalBarracuda] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.TundraTrout] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.UnicornFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.Wyverntail] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ItemID.ZombieFish] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<SelfSimilarStarfish>()] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<PenroseFish>()] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<Pufftail>()] = ModContent.ItemType<ShimmerproofFishingHook>();
            ItemID.Sets.ShimmerTransformToItem[ModContent.ItemType<FishroomMonarch>()] = ModContent.ItemType<ShimmerproofFishingHook>();
            #endregion
        }
		public override void SetDefaults(Item item)
		{
			Player player = Main.LocalPlayer;
			if (item.type == ItemID.SpiritFlame) //Changes the sound when using the Spirit Flame because I don't like the original sound :HoldingBackTearsWhileEatingOreos:
			{
				item.UseSound = SoundID.Item103;
			}
			if (item.type == ItemID.Handgun && ModContent.GetInstance<MDConfig>().ReTierHandgun) //Nerfs Handgun as it was re-tiered
			{
				item.damage = 19;
				item.useTime = 20;
				item.useAnimation = 20;
			}
			#region Edible Herbs
            //Give every vanilla herb a unique effect for the funsies
			if (item.type == ItemID.Blinkroot)
            {
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (11); //Shine
				item.buffTime = 1800;
            }
			if (item.type == ItemID.Deathweed)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (70); //Venom
				item.buffTime = 1800;
			}
			if (item.type == ItemID.Fireblossom)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (124); //Warmth
				item.buffTime = 1800;
			}
			if (item.type == ItemID.Daybloom)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (2); //Life Regen
				item.buffTime = 1800;
			}
			if (item.type == ItemID.Moonglow)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (20); //Poison
				item.buffTime = 1800;
			}
			if (item.type == ItemID.Shiverthorn)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.buffType = (46); //Chilled
				item.buffTime = 1800;
			}
			if (item.type == ItemID.Waterleaf)
			{
				item.useStyle = ItemUseStyleID.EatFood;
				item.useAnimation = 15;
				item.useTime = 15;
				item.UseSound = SoundID.Item2;
				item.consumable = true;
				item.healLife = 10;
				item.buffType = (BuffID.PotionSickness);
				item.buffTime = 600;
			}
			#endregion
            if (ALLists.TransmutableItems.TrueForAll(x => item.type != x))
            {
                item.AL().hasShimmerTransmutation = true; //Marks all items in the above list as having a shimmer transmutation
            }

        }

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (item.useAmmo == AmmoID.Dart)
            {
                if (player.GetModPlayer<MDPlayer>().DartKitBoost)
                {
                    damage += 0.15f;
                }
            }
        }

        public override void UpdateInventory(Item item, Player player)
        {
            if (item.type == ModContent.ItemType<NatureGuide>())
            {
                if (item.favorited)
                {
                    player.dontHurtCritters = true;
                    player.dontHurtNature = true;
                }
                player.cordage = true;
            }
        }

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            if (ModContent.GetInstance<MDConfig>().BootAccessoryAdditions)
            {
                if (item.type == ItemID.HellfireTreads)
                {
                    player.GetModPlayer<MDPlayer>().HellfireAdd = true;
                }
                if (item.type == ItemID.FairyBoots)
                {
                    player.GetModPlayer<MDPlayer>().FairyAdd = true;
                }
                if (item.type == ItemID.FlurryBoots)
                {
                    player.GetModPlayer<MDPlayer>().FlurryAdd = true;
                }
                if (item.type == ItemID.SailfishBoots)
                {
                    player.GetModPlayer<MDPlayer>().SailfishAdd = true;
                }
            }
        }

        public override void UpdateVanity(Item item, Player player)
        {
            if (item.type == ItemID.FlowerBoots || item.type == ItemID.FairyBoots)
            {
                player.flowerBoots = true;
                player.DoBootsEffect(player.DoBootsEffect_PlaceFlowersOnTile);
            }     
        }

        public override void UseAnimation(Item item, Player player)
        {
            if (player.GetModPlayer<MDPlayer>().GodWater && item.DamageType == DamageClass.Magic)
            {
                int damage = 60;
                if (player.ownedProjectileCounts[ModContent.ProjectileType<WaterPulse>()] < 1 && player.GetModPlayer<MDPlayer>().GodWaterCooldown == 0)
                {
                    Projectile.NewProjectile(player.GetSource_Accessory(new Item(ModContent.ItemType<GodsWaters>())), player.Center, new Vector2(0, 0), ModContent.ProjectileType<WaterPulse>(), damage, 0f, player.whoAmI);
                    player.GetModPlayer<MDPlayer>().GodWaterCooldown = 60;
                }
            }
            if (player.GetModPlayer<MDPlayer>().Duaten && item.DamageType == DamageClass.Magic)
            {
                int damage = 85;
                if (player.ownedProjectileCounts[ModContent.ProjectileType<SoulWaterPulse>()] < 1 && player.GetModPlayer<MDPlayer>().GodWaterCooldown == 0)
                {
                    Projectile.NewProjectile(player.GetSource_Accessory(new Item(ModContent.ItemType<DuatenAmulet>())), player.Center, new Vector2(0, 0), ModContent.ProjectileType<SoulWaterPulse>(), damage, 0f, player.whoAmI);
                    player.GetModPlayer<MDPlayer>().GodWaterCooldown = 60;
                }
            }
        }

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            //Adds Awakened Light herbs to the Herb Bag loot pool
            if (item.type == ItemID.HerbBag)
            {
                int[] herbs = new int[2]
                {
                    /*ModContent.ItemType<global::MultidimensionMod.Items.Materials.DreamLilyItem>(),
                    ModContent.ItemType<DreamLilySeeds>(),
                    ModContent.ItemType<global::MultidimensionMod.Items.Materials.DragonToothItem>(),
                    ModContent.ItemType<DragonToothSeeds>(),*/
                    ModContent.ItemType<global::MultidimensionMod.Items.Materials.IceblossomItem>(),
                    ModContent.ItemType<IceblossomSeeds>()
                };
                foreach (IItemDropRule herbBagAdditions in itemLoot.Get(includeGlobalDrops: false))
                {
                    HerbBagDropsItemDropRule herbRule = herbBagAdditions as HerbBagDropsItemDropRule;
                    if (herbRule != null)
                    {
                        HashSet<int> itemSet = new HashSet<int>(herbRule.dropIds);
                        itemSet.UnionWith(herbs);
                        herbRule.dropIds = itemSet.ToArray();
                        break;
                    }
                }
            }
        }

        public override bool PreDrawInInventory(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            //Based on Calamity Brimstone Locus code and Mod of Redemption Treasure Bag drawcode, credit goes to them
            if (!item.AL().hasShimmerTransmutation) //For some reason this needs to be false, I'm stupid and may fix this later lol
            {
                Texture2D itemTexture = TextureAssets.Item[item.type].Value;
                Rectangle itemFrame = (Main.itemAnimations[item.type] == null) ? itemTexture.Frame() : Main.itemAnimations[item.type].GetFrame(itemTexture);

                if (!Main.LocalPlayer.HasInInventory(ModContent.ItemType<MirrorOfOrigin>())) //Don't run drawcode if player doesn't have the Mirror of Origin
                    return true;

                Vector2 frameOrigin = itemFrame.Size() / 2f;
                Vector2 offset = new(item.width / 2 - frameOrigin.X, item.height - itemFrame.Height);
                Vector2 drawPos = item.position - Main.screenPosition + frameOrigin + offset;

                float time = Main.GlobalTimeWrappedHourly;

                time %= 4f;
                time /= 2f;

                if (time >= 1f)
                {
                    time = 2f - time;
                }

                time = time * 0.5f + 0.5f;

                for (float i = 0f; i < 1f; i += 0.34f)
                {
                    float radians = (i + time) * MathHelper.TwoPi;

                    spriteBatch.Draw(itemTexture, position + new Vector2(0f, 8f).RotatedBy(radians) * time, itemFrame, new Color(197, 121, 255, 77), 0f, frameOrigin, scale, SpriteEffects.None, 0);
                }

                return true;
            }
            return true;
        }

        public override bool CanUseItem(Item item, Player player)
        {
			if (item.type == ItemID.Waterleaf) //Waterleaf needs some Potion Sickness, since it heals now
            {
				return !player.HasBuff(BuffID.PotionSickness);
            }
			return true;
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ItemID.PickaxeAxe || item.type == ItemID.Drax) //Add tooltip that mentions dense chaos biome blocks being minable with this
            {
                TooltipLine line = new(Mod, "DraxTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.DraxDenseBlockTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            if (item.type == ItemID.Picksaw) //Add tooltip that mentions Dank Depthstone and Volcanic Rock being minable with this
            {
                tooltips.RemoveAll(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
                TooltipLine line = new(Mod, "PicksawTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.PicksawChaosCaveTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            if (item.type == ItemID.HellfireTreads && ModContent.GetInstance<MDConfig>().BootAccessoryAdditions) //Add tooltip that mentions its newly added effect
            {
                tooltips.RemoveAll(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
                TooltipLine line = new(Mod, "HellfireTreadsTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.HellfireTreadsTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            if (item.type == ItemID.FairyBoots && ModContent.GetInstance<MDConfig>().BootAccessoryAdditions) //Add tooltip that mentions its newly added effect
            {
                tooltips.RemoveAll(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
                TooltipLine line = new(Mod, "FairyBootsTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.FairyBootsTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            if (item.type == ItemID.FlurryBoots && ModContent.GetInstance<MDConfig>().BootAccessoryAdditions) //Add tooltip that mentions its newly added effect
            {
                tooltips.RemoveAll(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
                TooltipLine line = new(Mod, "FlurryBootsTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.FlurryBootsTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            if ((item.type == ItemID.SailfishBoots || item.type ==  ItemID.AmphibianBoots) && ModContent.GetInstance<MDConfig>().BootAccessoryAdditions) //Add tooltip that mentions its newly added effect
            {
                tooltips.RemoveAll(TooltipLine => TooltipLine.Name.Equals("Tooltip0"));
                TooltipLine line = new(Mod, "SailfishBootsTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.SailfishBootsTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
            }
            //Gives every herb a tooltip that describes what they do more or less vaguely
            if (item.type == ItemID.Blinkroot)
            {
                TooltipLine line = new(Mod, "BlinkrootTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.BlinkrootTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "BlinkrootBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.BlinkrootBloomTip"))
                        {
                            OverrideColor = Color.Orange
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Deathweed)
            {
                TooltipLine line = new(Mod, "DeathweedTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.DeathweedTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "DeathweedBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.DeathweedBloomTip"))
                        {
                            OverrideColor = Color.Purple
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Fireblossom)
            {
                TooltipLine line = new(Mod, "FireblossomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.FireblossomTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "FireblossomBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.FireblossomBloomTip"))
                        {
                            OverrideColor = Color.OrangeRed
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Daybloom)
            {
                TooltipLine line = new(Mod, "DaybloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.DaybloomTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "DaybloomBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.DaybloomBloomTip"))
                        {
                            OverrideColor = Color.Yellow
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Moonglow)
            {
                TooltipLine line = new(Mod, "MoonglowTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.MoonglowTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "MoonglowBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.MoonglowBloomTip"))
                        {
                            OverrideColor = Color.LightBlue
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Shiverthorn)
            {
                TooltipLine line = new(Mod, "ShiverthornTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.ShiverthornTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "ShiverthornBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.ShiverthornBloomTip"))
                        {
                            OverrideColor = Color.CornflowerBlue
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.Waterleaf)
            {
                TooltipLine line = new(Mod, "WaterleafTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.WaterleafTip"))
                {
                    OverrideColor = Color.White
                };
                tooltips.Add(line);
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<HerbGuide>()) || Main.LocalPlayer.HasInInventory(ModContent.ItemType<NatureGuide>()) || Main.LocalPlayer.GetModPlayer<MDPlayer>().herbBook)
                {
                    if (Main.keyState.PressingShift())
                    {
                        TooltipLine bloomLine = new(Mod, "ShiverthornBloomTip", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.WaterleafBloomTip"))
                        {
                            OverrideColor = Color.DeepSkyBlue
                        };
                        tooltips.Add(bloomLine);
                    }
                    else
                    {
                        TooltipLine shiftLine = new(Mod, "HoldShift", Language.GetTextValue("Mods.MultidimensionMod.MiscText.SpecialTooltips.Blooming"))
                        {
                            OverrideColor = Color.Gray,
                        };
                        tooltips.Add(shiftLine);
                    }
                }
            }
            if (item.type == ItemID.RodofDiscord || item.type == ItemID.Clentaminator || item.type == ItemID.BottomlessBucket || item.type == ItemID.BottomlessShimmerBucket)
            {
                if (Main.LocalPlayer.HasInInventory(ModContent.ItemType<MirrorOfOrigin>()))
                {

                    TooltipLine line = new(Mod, "ShimmerablePostMoonLord", Language.GetTextValue("Mods.MultidimensionMod.MiscText.VanillaTooltipEdits.ShimmerablePostMoonLord"))
                    {
                        OverrideColor = Color.White
                    };
                    tooltips.Add(line);
                }
            }
        }
    }
}