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
    public class HediffCompProperties_VoidDreamSleep : HediffCompProperties
    {
        public int nightmareTimeoutTicks = 3600;

        public HediffCompProperties_VoidDreamSleep()
        {
            compClass = typeof(HediffComp_VoidDreamSleep);
        }
    }
}
