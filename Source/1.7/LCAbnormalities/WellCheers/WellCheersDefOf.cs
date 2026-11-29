using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    [DefOf]
    public static class WellCheersDefOf
    {
        public static HediffDef LC_WellCheers_Red;
        public static HediffDef LC_WellCheers_Blue;
        public static HediffDef LC_WellCheers_Purple;
        public static HediffDef LC_WellCheers_DeepSleep;
        public static SoundDef LC_WellCheers_Drink;
        public static SoundDef LC_WellCheers_Drink_Male;
        public static SoundDef LC_WellCheers_Drink_Female;
        public static SoundDef LC_WellCheers_Dispense;
        public static SoundDef LC_WellCheers_Sleep;
        public static SoundDef LC_WellCheers_Dance;
        public static SoundDef LC_WellCheers_WorkLoop;
        public static JobDef LC_DrinkWellCheers;
        public static ThingDef LC_FX_WellCheersSeaWave;
        public static ThingDef LC_FX_WellCheersBubble;
        public static ThingDef LC_WellCheersMuzzleFizzFX;
        public static ThingDef LC_WellCheersSodaSplashFX;
        public static ThingDef LC_WellCheersHealMistFX;
        public static ThingDef LC_SodaSkillRunnerFX;
        public static AnimationDef WellCheers_Idle;
        public static AnimationDef WellCheers_Work;
        public static AnimationDef WellCheers_Dispense;
        public static AnimationDef WellCheers_Abduct;

        static WellCheersDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WellCheersDefOf));
        }
    }
}
