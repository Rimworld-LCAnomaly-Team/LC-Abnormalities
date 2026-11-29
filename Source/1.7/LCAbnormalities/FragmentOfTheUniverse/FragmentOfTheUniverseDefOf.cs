using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    [DefOf]
    public static class FragmentOfTheUniverseDefOf
    {
        public static ThingDef FragmentOfTheUniverseEgg;
        public static ThingDef LC_CosmosSongWaveFX;
        public static ThingDef LC_CosmosSpearSkillRunnerFX;

        public static DamageDef LC_Cosmos_SongWhite;
        public static HediffDef LC_CosmicEnlightenment;

        public static SoundDef LC_Cosmos_Default;
        public static SoundDef LC_Cosmos_Hit;
        public static SoundDef LC_Cosmos_Sing;
        public static SoundDef LC_Cosmos_SpearHit;

        public static AnimationDef Cosmos_Contained_Idle;
        public static AnimationDef Cosmos_Transform;
        public static AnimationDef Cosmos_Breached_Idle;
        public static AnimationDef Cosmos_Walk;
        public static AnimationDef Cosmos_Attack;
        public static AnimationDef Cosmos_Sing_Start;
        public static AnimationDef Cosmos_Sing;

        static FragmentOfTheUniverseDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FragmentOfTheUniverseDefOf));
        }
    }
}
