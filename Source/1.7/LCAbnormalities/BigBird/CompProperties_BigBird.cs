using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    public class CompProperties_BigBird : CompProperties_LCAbnormality
    {
        public int deathsPerCounterDrop = 5;
        public int enchantIntervalTicks = 240;
        public float enchantRadius = 14f;
        public float biteRange = 2.4f;
        public float biteDamage = 85f;

        public CompProperties_BigBird()
        {
            compClass = typeof(CompBigBird);
        }
    }
}
