using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    [DefOf]
    public static class FairyFestivalDefOf
    {
        public static HediffDef LC_FairyCare;
        public static SoundDef LC_FairyFestival_Special;
        public static SoundDef LC_FairyFestival_Dead;
        public static SoundDef LC_Wingbeat_Hit;

        public static AnimationDef FairyFestival_Idle;
        public static AnimationDef FairyFestival_Work;
        public static AnimationDef FairyFestival_GiveFairy;
        public static AnimationDef FairyFestival_Feast;

        public static ThingDef LC_FairyCareSwarmFX;
        public static ThingDef LC_FairyBlessingBurstFX;
        public static ThingDef LC_FairyDevourExecutionFX;
        public static ThingDef LC_WingbeatSlashFX;
        public static ThingDef LC_WingbeatLifestealFX;
        public static ThingDef LC_WingbeatSkillRunnerFX;

        static FairyFestivalDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FairyFestivalDefOf));
        }
    }
}
