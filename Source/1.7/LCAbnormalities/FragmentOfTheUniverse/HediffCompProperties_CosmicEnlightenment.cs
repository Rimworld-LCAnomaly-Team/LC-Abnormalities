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
    public class HediffCompProperties_CosmicEnlightenment : HediffCompProperties
    {
        public float maxShield = 50f;

        public HediffCompProperties_CosmicEnlightenment()
        {
            compClass = typeof(HediffComp_CosmicEnlightenment);
        }
    }
}
