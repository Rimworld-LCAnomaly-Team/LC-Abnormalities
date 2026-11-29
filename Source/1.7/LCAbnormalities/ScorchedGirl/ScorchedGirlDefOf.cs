using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    [DefOf]
    public static class ScorchedGirlDefOf
    {
        public static ThingDef ScorchedGirlEgg;

        // Sounds
        public static SoundDef LC_ScorchedGirl_Escape;
        public static SoundDef LC_ScorchedGirl_Fuse;
        public static SoundDef LC_ScorchedGirl_Explode;
        public static SoundDef LC_ScorchedGirl_SmallExplode;
        public static SoundDef LC_ScorchedGirl_WorkLoop;
        public static SoundDef LC_ScorchedGirl_Weeping;
        public static SoundDef LC_ScorchedGirl_Enter;
        public static SoundDef LC_ScorchedGirl_MatchStrike;
        public static SoundDef LC_ScorchedGirl_Walk;
        public static SoundDef LC_ScorchedGirl_Prime;
        public static SoundDef LC_ScorchedGirl_Death;
        public static SoundDef LC_ScorchedGirl_Cannon;

        // Animations
        public static AnimationDef ScorchedGirl_Idle;
        public static AnimationDef ScorchedGirl_Work;
        public static AnimationDef ScorchedGirl_Walk;
        public static AnimationDef ScorchedGirl_Attack;

        // Flecks (E.G.O. Weapon & Detonation VFX)
        public static FleckDef LC_FourthMatch_Muzzle;
        public static FleckDef LC_FourthMatch_Explosion;
        public static FleckDef LC_FourthMatch_HitRing;
        public static FleckDef LC_FourthMatch_Central;
        public static FleckDef LC_FourthMatch_Arc;
        public static FleckDef LC_FourthMatch_Glow;
        public static FleckDef LC_FourthMatch_Spark;
        public static FleckDef LC_ScorchedGirl_Mark;
        public static ThingDef LC_FourthMatchSkillRunnerFX;

        static ScorchedGirlDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ScorchedGirlDefOf));
        }
    }
}
