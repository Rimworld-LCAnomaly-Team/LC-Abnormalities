using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    public class CompProperties_DerFreischutz : CompProperties_LCAbnormality
    {
        public int requestShotCost = 10;
        public int readyDurationTicks = 50;
        public int portalCreateTick = 32;
        public int shootDurationTicks = 40;
        public int shootFireTick = 6;
        public int endDurationTicks = 30;

        public CompProperties_DerFreischutz()
        {
            compClass = typeof(CompDerFreischutz);
        }
    }
}
