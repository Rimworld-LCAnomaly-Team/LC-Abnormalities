using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    [DefOf]
    public static class BigBirdDefOf
    {
        public static HediffDef LC_BigBirdEnchanted;
        public static HediffDef LC_LampDazed;
        public static JobDef LC_BigBirdApproach;
        public static SoundDef LC_BigBird_Attract;
        public static SoundDef LC_BigBird_Dead1;
        public static SoundDef LC_BigBird_Dead2;
        public static SoundDef LC_BigBird_Walk;
        public static SoundDef LC_Lamp_Hammer;

        public static AnimationDef BigBird_Idle;
        public static AnimationDef BigBird_Work;
        public static AnimationDef BigBird_MindAttack;
        public static AnimationDef BigBird_Walk;
        public static AnimationDef BigBird_Attract;
        public static AnimationDef BigBird_Deadshot;

        public static ThingDef LC_BigBirdBlackoutAuraFX;
        public static ThingDef LC_BigBirdEnchantWaveFX;
        public static ThingDef LC_BigBirdEyeMarkFX;
        public static ThingDef LC_BigBirdBiteBurstFX;
        public static ThingDef LC_LampImpactFX;
        public static ThingDef LC_LampSkillBeaconFX;
        public static ThingDef LC_LampSkillRunnerFX;
        public static DamageDef LC_Lamp_SkillBlack;

        static BigBirdDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(BigBirdDefOf));
        }
    }
}
