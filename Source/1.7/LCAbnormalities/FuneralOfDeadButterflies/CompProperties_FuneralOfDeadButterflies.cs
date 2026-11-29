using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    public class CompProperties_FuneralOfDeadButterflies : CompProperties_LCAbnormality
    {
        public int burstIntervalTicks = 600;
        public int salvoIntervalTicks = 110;
        public float burstRadius = 6.5f;
        public float coffinStreamLength = 13f;
        public float coffinStreamHalfWidth = 1.75f;
        public float salvoRange = 18f;

        public CompProperties_FuneralOfDeadButterflies()
        {
            compClass = typeof(CompFuneralOfDeadButterflies);
        }
    }
}
