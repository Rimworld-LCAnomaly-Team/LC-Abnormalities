using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BackwardClock
{
    [DefOf]
    public static class BackwardClockDefOf
    {
        public static SoundDef LC_BackwardClock_On;
        public static SoundDef LC_BackwardClock_Put;
        public static SoundDef LC_BackwardClock_Work;
        public static SoundDef LC_BackwardClock_SkillStart;
        public static SoundDef LC_BackwardClock_SkillFinish;

        static BackwardClockDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(BackwardClockDefOf));
        }
    }
}
