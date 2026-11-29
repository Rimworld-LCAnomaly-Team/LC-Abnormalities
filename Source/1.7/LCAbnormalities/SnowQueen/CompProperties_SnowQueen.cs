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
    public class CompProperties_SnowQueen : CompProperties_LCAbnormality
    {
        public int freezeTimeoutTicks = 5400;
        public float normalKissChance = 0.50f;
        public float badKissChance = 1.0f;
        public int duelDurationTicks = 240;
        public FloatRange duelWhiteDamageTotalRange = new FloatRange(10f, 14f);

        public CompProperties_SnowQueen()
        {
            compClass = typeof(CompSnowQueen);
        }
    }
}
