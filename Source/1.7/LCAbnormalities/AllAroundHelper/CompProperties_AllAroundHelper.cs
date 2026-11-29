using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.AllAroundHelper
{
    public class CompProperties_AllAroundHelper : CompProperties_LCAbnormality
    {
        public int chargeWindupTicks = 96;
        public int dashDurationTicks = 42;
        public int shutdownDurationTicks = 180;
        public int dashCooldownTicks = 60;
        public float dashRange = 14f;
        public float dashDamageMin = 18f;
        public float dashDamageMax = 28f;

        public CompProperties_AllAroundHelper()
        {
            compClass = typeof(CompAllAroundHelper);
        }
    }
}
