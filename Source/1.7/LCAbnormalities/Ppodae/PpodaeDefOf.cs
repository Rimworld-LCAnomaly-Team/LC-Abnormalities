using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Ppodae
{
    [DefOf]
    public static class PpodaeDefOf
    {
        public static ThingDef PpodaeEgg;
        public static ThingDef LC_PpodaeSlamFX;
        public static ThingDef LC_SoCuteSkillRunnerFX;

        public static SoundDef LC_Ppodae_Bark;
        public static SoundDef LC_Ppodae_Transform;
        public static SoundDef LC_Ppodae_Atk;
        public static SoundDef LC_Ppodae_Dead;
        public static SoundDef LC_Ppodae_Fist;

        public static AnimationDef Ppodae_Puppy_Idle;
        public static AnimationDef Ppodae_Puppy_Bark;
        public static AnimationDef Ppodae_Puppy_Eat;
        public static AnimationDef Ppodae_Frenzy_Idle;
        public static AnimationDef Ppodae_Frenzy_Walk;
        public static AnimationDef Ppodae_Frenzy_Attack;
        public static AnimationDef Ppodae_Frenzy_Dead;

        static PpodaeDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(PpodaeDefOf));
        }
    }
}
