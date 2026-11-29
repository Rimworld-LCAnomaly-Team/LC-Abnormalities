using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class CompProperties_WarmHeartedWoodsman : CompProperties_LCAbnormality
    {
        public float healOnEatCorpse = 95f;
        public float chopMinDmg = 20f;
        public float chopMaxDmg = 28f;
        public int chopAnimTicks = 56;
        public int eatHeartTicks = 110;
        public int awakenTicks = 40;

        public CompProperties_WarmHeartedWoodsman()
        {
            compClass = typeof(CompWarmHeartedWoodsman);
        }
    }
}
