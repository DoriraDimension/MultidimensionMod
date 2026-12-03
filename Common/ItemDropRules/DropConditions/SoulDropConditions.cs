using MultidimensionMod.Common.Globals;
using MultidimensionMod.Common.Systems;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace MultidimensionMod.Common.ItemDropRules.DropConditions
{
    #region King Slime
    public class NotDownedKingSlimeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedKingSlimeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedSlimeKing;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Mushroom Monarch
    public class NotDownedMushroomCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedMushroomCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !DownedSystem.downedMonarch;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Eye of Cthulhu
    public class NotDownedEyeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedEyeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedBoss1;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Feudal Fungus
    public class NotDownedFungusCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedFungusCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !DownedSystem.downedFungus;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Eater of Worlds
    public class NotDownedEaterCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedEaterCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !DownedSystem.downedEaterOfWorlds;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Brain of Cthulhu
    public class NotDownedBrainCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedBrainCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !DownedSystem.downedBrainOfCthulhu;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Queen Bee
    public class NotDownedBeeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedBeeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedQueenBee;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Deerclops
    public class NotDownedDeerCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedDeerCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedDeerclops;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Skeletron
    public class NotDownedSkeletonCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedSkeletonCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedBoss3;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Smiley
    public class NotDownedSmileyCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedSmileyCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !DownedSystem.downedSmiley;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Wall of Flesh
    public class IsNotHardmode : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public IsNotHardmode()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !Main.hardMode;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Queen Slime
    public class NotDownedQSlimeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedQSlimeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedQueenSlime;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Twins
    public class NotDownedTwinsCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedTwinsCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedMechBoss2;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Destroyer
    public class NotDownedWormCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedWormCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedMechBoss1;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Skeletron Prime
    public class NotDownedPrimeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedPrimeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedMechBoss3;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Plantera
    public class NotDownedPlantCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedPlantCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedPlantBoss;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Golem
    public class NotDownedGolemCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedGolemCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedGolemBoss;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Duke Fishron
    public class NotDownedDukeCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedDukeCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedFishron;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Empress of Light
    public class NotDownedEmpressCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedEmpressCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedEmpressOfLight;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Lunatic Cultist
    public class NotDownedCultCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedCultCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedAncientCultist;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion

    #region Moon Lord
    public class NotDownedMoonCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public NotDownedMoonCondition()
        {
            Description ??= Language.GetOrRegister("Mods.MultidimensionMod.MiscText.DropConditions.ClaimableSoulCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return !NPC.downedMoonlord;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
    #endregion
}