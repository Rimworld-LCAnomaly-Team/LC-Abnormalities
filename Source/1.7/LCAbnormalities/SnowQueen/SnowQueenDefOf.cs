using System.Collections.Generic;
using System.Linq;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    [DefOf]
    public static class SnowQueenDefOf
    {
        public static HediffDef LC_SnowQueenKiss;
        public static HediffDef LC_FrostSlow;
        public static ThingDef Accessory_SnowQueen;
        public static JobDef LC_DuelSnowQueen;

        public static SoundDef LC_SnowQueen_Kiss1;
        public static SoundDef LC_SnowQueen_Kiss2;
        public static SoundDef LC_SnowQueen_Kiss3;
        public static SoundDef LC_SnowQueen_EnergyFreeze;
        public static SoundDef LC_SnowQueen_EnergyMelt;
        public static SoundDef LC_SnowQueen_Filter_On;
        public static SoundDef LC_SnowQueen_Filter_Off;
        public static SoundDef LC_SnowQueen_Fight;
        public static SoundDef LC_SnowQueen_Win;
        public static SoundDef LC_SnowQueen_Win_Sword;
        public static SoundDef LC_SnowQueen_Lose;
        public static SoundDef LC_SnowQueen_Lose_Sword;

        public static AnimationDef SnowQueen_Idle;
        public static AnimationDef SnowQueen_Work;
        public static AnimationDef SnowQueen_KissFirst;
        public static AnimationDef SnowQueen_KissSecond;
        public static AnimationDef SnowQueen_KissThird;
        public static AnimationDef SnowQueen_Duel;
        public static AnimationDef SnowQueen_DuelWin;

        static SnowQueenDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(SnowQueenDefOf));
        }
    }
}
