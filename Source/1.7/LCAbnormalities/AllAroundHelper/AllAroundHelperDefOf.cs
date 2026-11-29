using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.AllAroundHelper
{
    [DefOf]
    public static class AllAroundHelperDefOf
    {
        public static SoundDef LC_AllAroundHelper_Gaging;
        public static SoundDef LC_AllAroundHelper_GageMax;
        public static SoundDef LC_AllAroundHelper_GageMaxSequence;
        public static SoundDef LC_AllAroundHelper_Rise;
        public static SoundDef LC_AllAroundHelper_SystemOff;
        public static SoundDef LC_AllAroundHelper_Spark;
        public static SoundDef LC_AllAroundHelper_Transform;
        public static SoundDef LC_GrinderMk4_Hit;

        public static AnimationDef AllAroundHelper_Lv1_Idle;
        public static AnimationDef AllAroundHelper_Lv2_Idle;
        public static AnimationDef AllAroundHelper_Work;
        public static AnimationDef AllAroundHelper_Breached_Move;
        public static AnimationDef AllAroundHelper_Charge;
        public static AnimationDef AllAroundHelper_Spin;
        public static AnimationDef AllAroundHelper_Shutdown;

        public static ThingDef LC_HelperChargeTelegraphFX;
        public static ThingDef LC_HelperSawVortexFX;
        public static ThingDef LC_HelperDashTrailFX;
        public static ThingDef LC_GrinderSawSlashFX;
        public static ThingDef LC_GrinderFlurryFX;
        public static ThingDef LC_HelperSparkBurstFX;
        public static ThingDef LC_GrinderMk4SkillRunnerFX;

        static AllAroundHelperDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(AllAroundHelperDefOf));
        }
    }
}
