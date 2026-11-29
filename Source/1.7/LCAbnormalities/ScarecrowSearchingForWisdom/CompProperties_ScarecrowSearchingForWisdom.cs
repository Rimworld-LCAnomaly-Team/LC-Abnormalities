using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class CompProperties_ScarecrowSearchingForWisdom : CompProperties_LCAbnormality
    {
        public int drainDurationTicks = 210;
        public int drainPulseIntervalTicks = 30;
        public float drainHealPerPulse = 22f;
        public float attackMinDmg = 14f;
        public float attackMaxDmg = 20f;
        public int attackAnimTicks = 42;

        public CompProperties_ScarecrowSearchingForWisdom()
        {
            compClass = typeof(CompScarecrowSearchingForWisdom);
        }
    }
}
