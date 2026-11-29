using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    [DefOf]
    public static class FuneralDefOf
    {
        public static SoundDef LC_Funeral_WorkLoop;
        public static SoundDef LC_Funeral_Attack;
        public static SoundDef LC_Funeral_Open;
        public static SoundDef LC_Funeral_Skill;
        public static SoundDef LC_Funeral_Close;
        public static SoundDef LC_Funeral_Dead;
        public static SoundDef LC_SolemnLament_BloomWhite;
        public static SoundDef LC_SolemnLament_BloomBlack;
        public static SoundDef LC_SolemnLament_Shoot;
        public static ThingDef LC_SolemnLamentButterflyBloom;
        public static ThingDef LC_SolemnLamentButterflyFlutter;
        public static ThingDef LC_SolemnLamentButterflyStream;
        public static ThingDef LC_SolemnLamentSkillRunnerFX;

        static FuneralDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FuneralDefOf));
        }
    }
}
