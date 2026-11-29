using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    [DefOf]
    public static class ScarecrowDefOf
    {
        public static ThingDef ScarecrowSearchingForWisdomEgg;
        public static ThingDef LC_ScarecrowDrainBeamFX;
        public static ThingDef LC_HarvestSkillRunnerFX;

        public static SoundDef LC_Scarecrow_Start;
        public static SoundDef LC_Scarecrow_Atk;
        public static SoundDef LC_Scarecrow_Drink;
        public static SoundDef LC_Scarecrow_Dead;
        public static SoundDef LC_Scarecrow_SpearHit;

        public static AnimationDef Scarecrow_Contained_Idle;
        public static AnimationDef Scarecrow_Breached_Idle;
        public static AnimationDef Scarecrow_Walk;
        public static AnimationDef Scarecrow_Attack1;
        public static AnimationDef Scarecrow_Attack2;
        public static AnimationDef Scarecrow_Drink;
        public static AnimationDef Scarecrow_Dead;

        static ScarecrowDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ScarecrowDefOf));
        }
    }
}
