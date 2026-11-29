using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    [DefOf]
    public static class VoidDreamDefOf
    {
        public static ThingDef VoidDreamEgg;
        public static HediffDef LC_VoidDreamSleep;
        public static JobDef LC_WakeVoidDreamSleeper;
        public static SoundDef LC_VoidDream_Change;
        public static SoundDef LC_VoidDream_Shout;
        public static SoundDef LC_VoidDream_Skill;
        public static SoundDef LC_VoidDream_Ball;
        public static SoundDef LC_VoidDream_Default;
        public static SoundDef LC_VoidDream_EgoShot;

        public static AnimationDef VoidDream_SheepIdle;
        public static AnimationDef VoidDream_SheepWalk;
        public static AnimationDef VoidDream_Transform;
        public static AnimationDef VoidDream_RoosterIdle;
        public static AnimationDef VoidDream_RoosterWalk;
        public static AnimationDef VoidDream_RoosterCrowStart;
        public static AnimationDef VoidDream_RoosterCrowLoop;
        public static AnimationDef VoidDream_RoosterCrowEnd;

        public static ThingDef LC_VoidDreamSleepOrbFX;
        public static ThingDef LC_VoidDreamCrowWaveFX;
        public static ThingDef LC_VoidDreamSleepAuraFX;
        public static ThingDef LC_VoidDreamNightmareBurstFX;
        public static ThingDef LC_VoidDreamSkillRunnerFX;

        static VoidDreamDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(VoidDreamDefOf));
        }
    }
}
