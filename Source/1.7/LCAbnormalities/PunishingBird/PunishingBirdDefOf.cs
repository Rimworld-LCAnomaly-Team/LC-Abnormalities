using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.PunishingBird
{
    [DefOf]
    public static class PunishingBirdDefOf
    {
        public static ThingDef PunishingBirdEgg;
        public static HediffDef LC_PunishingBirdEnragedBuff;
        public static SoundDef LC_PunishingBird_Hit;
        public static SoundDef LC_PunishingBird_Open;
        public static SoundDef LC_PunishingBird_WingFlap;
        public static SoundDef LC_PunishingBird_MawBite;
        public static SoundDef LC_PunishingBird_BeakShot;

        public static ThingDef LC_BeakTracerFX;
        public static ThingDef LC_BeakImpactFX;
        public static ThingDef LC_BeakSkillRunnerFX;

        public static AnimationDef PunishingBird_Idle;
        public static AnimationDef PunishingBird_Work;
        public static AnimationDef PunishingBird_Fly;
        public static AnimationDef PunishingBird_FlyIdle;
        public static AnimationDef PunishingBird_Peck;
        public static AnimationDef PunishingBird_EnragedFly;
        public static AnimationDef PunishingBird_EnragedAttack;

        static PunishingBirdDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(PunishingBirdDefOf));
        }
    }
}
