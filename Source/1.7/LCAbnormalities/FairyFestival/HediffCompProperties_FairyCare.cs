using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    public class HediffCompProperties_FairyCare : HediffCompProperties
    {
        public float healPerPulse = 2f;
        public float mentalRestorePerPulse = 0.03f;
        public int pulseIntervalTicks = 250;

        public HediffCompProperties_FairyCare()
        {
            compClass = typeof(HediffComp_FairyCare);
        }
    }
}
