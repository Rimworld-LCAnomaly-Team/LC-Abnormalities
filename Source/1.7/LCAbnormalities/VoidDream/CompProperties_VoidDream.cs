using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    public class CompProperties_VoidDream : CompProperties_LCAbnormality
    {
        public int crowIntervalTicks = 420;
        public float crowRadius = 10f;
        public int orbIntervalTicks = 210;
        public float orbRange = 14f;
        public int orbVolleyCount = 4;
        public int sheepCalmReturnTicks = 3600;

        public CompProperties_VoidDream()
        {
            compClass = typeof(CompVoidDream);
        }
    }
}
