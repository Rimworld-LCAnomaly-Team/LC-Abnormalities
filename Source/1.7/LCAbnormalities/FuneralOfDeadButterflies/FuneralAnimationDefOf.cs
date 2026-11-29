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
    public static class FuneralAnimationDefOf
    {
        public static AnimationDef Funeral_Idle;
        public static AnimationDef Funeral_Work;
        public static AnimationDef Funeral_SideIdle;
        public static AnimationDef Funeral_Walk;
        public static AnimationDef Funeral_Attack;
        public static AnimationDef Funeral_CoffinOpen;
        public static AnimationDef Funeral_CoffinLoop;
        public static AnimationDef Funeral_CoffinClose;

        static FuneralAnimationDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FuneralAnimationDefOf));
        }
    }
}
