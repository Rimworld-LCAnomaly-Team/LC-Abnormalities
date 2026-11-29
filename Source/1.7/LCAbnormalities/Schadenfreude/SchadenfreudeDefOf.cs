using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Schadenfreude
{
    [DefOf]
    public static class SchadenfreudeDefOf
    {
        public static HediffDef LC_GazeRending;

        public static SoundDef LC_Schadenfreude_Attack;
        public static SoundDef LC_Schadenfreude_Blood;
        public static SoundDef LC_Schadenfreude_Dead1;
        public static SoundDef LC_Schadenfreude_Dead2;
        public static SoundDef LC_Schadenfreude_Skill;
        public static SoundDef LC_Schadenfreude_SkillStart;
        public static SoundDef LC_Schadenfreude_SkillEnd;
        public static SoundDef LC_Schadenfreude_Transform;
        public static SoundDef LC_Gaze_Saw;
        public static SoundDef LC_Gaze_SawLoop;

        public static AnimationDef Schadenfreude_Box_Idle;
        public static AnimationDef Schadenfreude_Box_WorkWatched;
        public static AnimationDef Schadenfreude_Transform;
        public static AnimationDef Schadenfreude_Active_Idle;
        public static AnimationDef Schadenfreude_Walk;
        public static AnimationDef Schadenfreude_DrillAttack;
        public static AnimationDef Schadenfreude_SawWindup;
        public static AnimationDef Schadenfreude_SawSpin;
        public static AnimationDef Schadenfreude_SawRetract;

        public static ThingDef LC_SchadenfreudeWatchAuraFX;
        public static ThingDef LC_SchadenfreudeKeyholePulseFX;
        public static ThingDef LC_SchadenfreudeSawVortexFX;
        public static ThingDef LC_SchadenfreudeDrillThrustFX;
        public static ThingDef LC_SchadenfreudeBloodBurstFX;
        public static ThingDef LC_GazeSawSlashFX;
        public static ThingDef LC_GazeFlurryFX;
        public static ThingDef LC_GazeSkillRunnerFX;
        public static DamageDef LC_Gaze_SkillRed;

        static SchadenfreudeDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(SchadenfreudeDefOf));
        }
    }
}
