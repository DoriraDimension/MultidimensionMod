using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace MultidimensionMod.Common.Systems
{
    public class DownedSystem : ModSystem
    {
        public static bool seenFU;
        public static bool seenHell;
        public static bool seenDungeon;
        public static bool seenTemple;
        public static bool seenAether;
        public static bool downedSmiley;
        public static bool downedGrudge;
        public static bool metAdel;
        public static bool metVertrarius;
        public static bool listenedToNonsense;
        public static bool seenMushroom;
        public static bool downedMonarch;
        public static bool metDapper;
        public static bool downedFungus;
        public static bool sawUmosTransition;
        public static bool seenInferno;
        public static bool seenVolcano;
        public static bool downedGrips;
        public static bool seenMire;
        public static bool seenLake;
        public static bool seenFeudalIntro;
        public static bool consumedTheFish;
        public static bool usedLicense;
        public static bool metAdmin;
        public static bool gottenShadeEye;
        public static bool survivedMadness;
        public static bool downedEaterOfWorlds;
        public static bool downedBrainOfCthulhu;

        public override void OnWorldLoad()
        {
            seenFU = false;
            seenHell = false;
            seenDungeon = false;
            seenTemple = false;
            seenAether = false;
            downedSmiley = false;
            downedGrudge = false;
            metAdel = false;
            metVertrarius = false;
            listenedToNonsense = false;
            seenMushroom = false;
            downedMonarch = false;
            metDapper = false;
            downedFungus = false;
            sawUmosTransition = false;
            seenInferno = false;
            seenVolcano = false;
            downedGrips = false;
            seenMire = false;
            seenLake = false;
            seenFeudalIntro = false;
            consumedTheFish = false;
            usedLicense = false;
            metAdmin = false;
            gottenShadeEye = false;
            survivedMadness = false;
            downedEaterOfWorlds = false;
            downedBrainOfCthulhu = false;
        }

        public override void OnWorldUnload()
        {
            seenFU = false;
            seenHell = false;
            seenDungeon = false;
            seenTemple = false;
            seenAether = false;
            downedSmiley = false;
            downedGrudge = false;
            metAdel = false;
            metVertrarius = false;
            listenedToNonsense = false;
            seenMushroom = false;
            downedMonarch = false;
            metDapper = false;
            downedFungus = false;
            sawUmosTransition = false;
            seenInferno = false;
            seenVolcano = false;
            downedGrips = false;
            seenMire = false;
            seenLake = false;
            seenFeudalIntro = false;
            consumedTheFish = false;
            usedLicense = false;
            metAdmin = false;
            gottenShadeEye = false;
            survivedMadness = false;
            downedEaterOfWorlds = false;
            downedBrainOfCthulhu = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            var downed = new List<string>();

            if (seenFU)
                downed.Add("seenFU");
            if (seenHell)
                downed.Add("seenHell");
            if (seenDungeon)
                downed.Add("seenDungeon");
            if (seenTemple)
                downed.Add("seenTemple");
            if (seenAether)
                downed.Add("seenAether");
            if (downedSmiley)
                downed.Add("downedSmiley");
            if (downedGrudge)
                downed.Add("downedGrudge");
            if (metAdel)
                downed.Add("metAdel");
            if (metVertrarius)
                downed.Add("metVertrarius");
            if (listenedToNonsense)
                downed.Add("listenedToNonsense");
            if (seenMushroom)
                downed.Add("seenMushroom");
            if (downedMonarch)
                downed.Add("downedMonarch");
            if (metDapper)
                downed.Add("metDapper");
            if (downedFungus)
                downed.Add("downedFungus");
            if (sawUmosTransition)
                downed.Add("sawUmosTransition");
            if (seenInferno)
                downed.Add("seenInferno");
            if (seenVolcano)
                downed.Add("seenVolcano");
            if (downedGrips)
                downed.Add("downedGrips");
            if (seenMire)
                downed.Add("seenMire");
            if (seenLake)
                downed.Add("seenLake");
            if (seenFeudalIntro)
                downed.Add("seenFeudalIntro");
            if (consumedTheFish)
                downed.Add("consumedTheFish");
            if (usedLicense)
                downed.Add("usedLicense");
            if (metAdmin)
                downed.Add("metAdmin");
            if (gottenShadeEye)
                downed.Add("gottenShadeEye");
            if (survivedMadness)
                downed.Add("survivedMadness");
            if (downedEaterOfWorlds)
                downed.Add("downedEaterOfWorlds");
            if (downedBrainOfCthulhu)
                downed.Add("downedBrainOfCthulhu");

            tag["downed"] = downed;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var downed = tag.GetList<string>("downed");

            seenFU = downed.Contains("seenFU");
            seenHell = downed.Contains("seenHell");
            seenDungeon = downed.Contains("seenDungeon");
            seenTemple = downed.Contains("seenTemple");
            seenAether = downed.Contains("seenAether");
            downedSmiley = downed.Contains("downedSmiley");
            downedGrudge = downed.Contains("downedGrudge");
            metAdel = downed.Contains("metAdel");
            metVertrarius = downed.Contains("metVertrarius");
            listenedToNonsense = downed.Contains("listenedToNonsense");
            seenMushroom = downed.Contains("seenMushroom");
            downedMonarch = downed.Contains("downedMonarch");
            metDapper = downed.Contains("metDapper");
            downedFungus = downed.Contains("downedFungus");
            sawUmosTransition = downed.Contains("sawUmosTransition");
            seenInferno = downed.Contains("seenInferno");
            seenVolcano = downed.Contains("seenVolcano");
            downedGrips = downed.Contains("downedGrips");
            seenMire = downed.Contains("seenMire");
            seenLake = downed.Contains("seenLake");
            seenFeudalIntro = downed.Contains("seenFeudalIntro");
            consumedTheFish = downed.Contains("consumedTheFish");
            usedLicense = downed.Contains("usedLicense");
            metAdmin = downed.Contains("metAdmin");
            gottenShadeEye = downed.Contains("gottenShadeEye");
            survivedMadness = downed.Contains("survivedMadness");
            downedEaterOfWorlds = downed.Contains("downedEaterOfWorlds");
            downedBrainOfCthulhu = downed.Contains("downedBrainOfCthulhu");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = seenFU;
            flags[1] = seenHell;
            flags[2] = seenDungeon;
            flags[3] = seenTemple;
            flags[4] = seenAether;
            flags[5] = downedSmiley;
            flags[6] = downedGrudge;
            flags[7] = metAdel;
            writer.Write(flags);

            var flags2 = new BitsByte();
            flags2[0] = metVertrarius;
            flags2[1] = listenedToNonsense;
            flags2[2] = seenMushroom;
            flags2[3] = downedMonarch;
            flags2[4] = metDapper;
            flags2[5] = downedFungus;
            flags2[6] = sawUmosTransition;
            flags2[7] = seenInferno;
            writer.Write(flags2);

            var flags3 = new BitsByte();
            flags3[0] = seenVolcano;
            flags3[1] = downedGrips;
            flags3[2] = seenMire;
            flags3[3] = seenLake;
            flags3[4] = seenFeudalIntro;
            flags3[5] = consumedTheFish;
            flags3[6] = usedLicense;
            flags3[7] = metAdmin;
            writer.Write(flags3);

            var flags4 = new BitsByte();
            flags4[0] = gottenShadeEye;
            flags4[1] = survivedMadness;
            flags4[2] = downedEaterOfWorlds;
            flags4[3] = downedBrainOfCthulhu;
            writer.Write(flags3);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            seenFU = flags[0];
            seenHell = flags[1];
            seenDungeon = flags[2];
            seenTemple = flags[3];
            seenAether = flags[4];
            downedSmiley = flags[5];
            downedGrudge = flags[6];
            metAdel = flags[7];

            BitsByte flags2 = reader.ReadByte();
            metVertrarius = flags2[0];
            listenedToNonsense = flags2[1];
            seenMushroom = flags2[2];
            downedMonarch = flags2[3];
            metDapper = flags2[4];
            downedFungus = flags2[5];
            sawUmosTransition = flags2[6];
            seenInferno = flags2[7];

            BitsByte flags3 = reader.ReadByte();
            seenVolcano = flags3[0];
            downedGrips = flags3[1];
            seenMire = flags3[2];
            seenLake = flags3[3];
            seenFeudalIntro = flags3[4];
            consumedTheFish = flags3[5];
            usedLicense = flags3[6];
            metAdmin = flags3[7];

            BitsByte flags4 = reader.ReadByte();
            gottenShadeEye = flags4[0];
            survivedMadness = flags4[1];
            downedEaterOfWorlds = flags4[2];
            downedBrainOfCthulhu = flags4[3];
        }
    }

    public class MemorySystem : ModSystem
    {
        public static bool seenFungusMemory;
        public static bool summonedMoonSword;
        public static bool obtainedSlimeBelt;
        public static bool obtainedSlimeBelt2;
        public static bool obtainedBrick;
        public static bool obtainedHollowStar;
        public static bool obtainedNeuralWaves;
        public static bool obtainedRotSpit;
        public static bool obtainedMechLens;
        public static bool obtainedMechBrain;
        public static bool obtainedMechConverter;
        public static bool obtainedGodWater;

        public override void OnWorldLoad()
        {
            seenFungusMemory = false;
            summonedMoonSword = false;
            obtainedSlimeBelt = false;
            obtainedSlimeBelt2 = false;
            obtainedHollowStar = false;
            obtainedNeuralWaves = false;
            obtainedRotSpit = false;
            obtainedMechLens = false;
            obtainedMechBrain = false;
            obtainedMechConverter = false;
            obtainedGodWater = false;
        }

        public override void OnWorldUnload()
        {
            seenFungusMemory = false;
            summonedMoonSword = false;
            obtainedSlimeBelt = false;
            obtainedSlimeBelt2 = false;
            obtainedBrick = false;
            obtainedHollowStar = false;
            obtainedNeuralWaves = false;
            obtainedRotSpit = false;
            obtainedMechLens = false;
            obtainedMechBrain = false;
            obtainedMechConverter = false;
            obtainedGodWater = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            var downed = new List<string>();

            if (seenFungusMemory)
                downed.Add("seenFungusMemory");
            if (summonedMoonSword)
                downed.Add("summonedMoonSword");
            if (obtainedSlimeBelt)
                downed.Add("obtainedSlimeBelt");
            if (obtainedSlimeBelt2)
                downed.Add("obtainedSlimeBelt2");
            if (obtainedBrick)
                downed.Add("obtainedBrick");
            if (obtainedHollowStar)
                downed.Add("obtainedHollowStar");
            if (obtainedNeuralWaves)
                downed.Add("obtainedNeuralWaves");
            if (obtainedRotSpit)
                downed.Add("obtainedRotSpit");
            if (obtainedMechLens)
                downed.Add("obtainedMechLens");
            if (obtainedMechBrain)
                downed.Add("obtainedMechBrain");
            if (obtainedMechConverter)
                downed.Add("obtainedMechConverter");
            if (obtainedGodWater)
                downed.Add("obtainedGodWater");

            tag["memory"] = downed;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            var downed = tag.GetList<string>("memory");

            seenFungusMemory = downed.Contains("seenMemory");
            summonedMoonSword = downed.Contains("summonedMoonSword");
            obtainedSlimeBelt = downed.Contains("obtainedSlimeBelt");
            obtainedSlimeBelt2 = downed.Contains("obtainedSlimeBelt2");
            obtainedBrick = downed.Contains("obtainedBrick");
            obtainedHollowStar = downed.Contains("obtainedHollowStar");
            obtainedNeuralWaves = downed.Contains("obtainedNeuralWaves");
            obtainedRotSpit = downed.Contains("obtainedRotSpit");
            obtainedMechLens = downed.Contains("obtainedMechLens");
            obtainedMechBrain = downed.Contains("obtainedMechBrain");
            obtainedMechConverter = downed.Contains("obtainedMechConverter");
            obtainedGodWater = downed.Contains("obtainedGodWater");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = seenFungusMemory;
            flags[1] = summonedMoonSword;
            flags[2] = obtainedSlimeBelt;
            flags[3] = obtainedSlimeBelt2;
            flags[4] = obtainedBrick;
            flags[5] = obtainedHollowStar;
            flags[6] = obtainedNeuralWaves;
            flags[7] = obtainedRotSpit;
            writer.Write(flags);

            var flags2 = new BitsByte();
            flags2[0] = obtainedMechLens;
            flags2[1] = obtainedMechBrain;
            flags2[2] = obtainedMechConverter;
            flags2[3] = obtainedGodWater;
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            seenFungusMemory = flags[0];
            summonedMoonSword = flags[1];
            obtainedSlimeBelt = flags[2];
            obtainedSlimeBelt2 = flags[3];
            obtainedBrick = flags[4];
            obtainedHollowStar = flags[5];
            obtainedNeuralWaves = flags[6];
            obtainedRotSpit = flags[7];

            BitsByte flags2 = reader.ReadByte();
            obtainedMechLens = flags2[0];
            obtainedMechBrain = flags2[1];
            obtainedMechConverter = flags2[2];
            obtainedGodWater = flags2[3];
        }
    }
}
