using Terraria;
using Microsoft.Xna.Framework;
using MultidimensionMod.Base;
using Terraria.ModLoader;

namespace MultidimensionMod.Rarities
{
	public class KingSlimeSoulRarity : ModRarity
	{
		public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.KingSlimeBlue, MDColors.KingSlimeGold, MDColors.KingSlimeBlue);

		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			return Type;
		}
	}

    public class MushroomSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.MushMonOrange, MDColors.MushMonRed, MDColors.MushMonOrange);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class EyeSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.EyeBlue, MDColors.EyeWhite, MDColors.EyeRed, MDColors.EyeBlue);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class GlowshroomSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.FeudalPaleYellow, MDColors.FeudalBlue, MDColors.FeudalPaleYellow);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class WormSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.EaterFlesh, MDColors.EaterGoop, MDColors.EaterFlesh);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class BrainSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.BrainBrightRed, MDColors.BrainDeepRed, MDColors.BrainBrightRed);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class BeeSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.QueenBeePurple, MDColors.QueenBeeYellow, MDColors.QueenBeePurple);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class DeerSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.DeerGray, MDColors.DeerShadow, MDColors.DeerGray);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class SkeletonSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.Bone, MDColors.DarkBone, MDColors.Bone);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class SmileySoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.SmileyYellow, MDColors.SmileyPale, MDColors.SmileyYellow);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class WallSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.WallFlesh, MDColors.WallDark, MDColors.WallLight, MDColors.WallFlesh);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class WomanSlimeSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.QueenSlimePink, MDColors.QueenSlimeSilver, MDColors.QueenSlimePink);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class TwinSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.MechMetal, MDColors.SightSoul, MDColors.MechMetal);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class MetalWormSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.MechMetal, MDColors.MightSoul, MDColors.MechMetal);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class PrimeSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.MechMetal, MDColors.FrightSoul, MDColors.MechMetal);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class PlantSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.PlantPink, MDColors.PlantGreen, MDColors.PlantPink);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class GolemSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.GolemBrown, MDColors.GolemOrange, MDColors.GolemBrown);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class DukeSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.DukeGreen, MDColors.DukeBlue, MDColors.DukeGreen);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class EmpressSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.EmpressYellow, MDColors.EmpressBlue, MDColors.EmpressPink, MDColors.EmpressYellow);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class CultistSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.CultistSolar, MDColors.CultistVortex, MDColors.CultistNebula, MDColors.CultistStardust, MDColors.CultistSolar);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }

    public class MoonSoulRarity : ModRarity
    {
        public override Color RarityColor => BaseUtility.MultiLerpColor(Main.LocalPlayer.miscCounter % 100 / 100f, MDColors.MoonBrightGreen, MDColors.MoonDarkGreen, MDColors.MoonBrightGreen);

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            return Type;
        }
    }
}