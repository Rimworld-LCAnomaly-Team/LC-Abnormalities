using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    public class CompProperties_ScorchedGirl : CompProperties_LCAbnormality
    {
        public int fuseDurationTicks = 1200;
        public int primeDurationTicks = 90;
        public float explosionRadius = 4.2f;
        public int explosionDamage = 38;
        public float detonateDistance = 1.8f;

        public CompProperties_ScorchedGirl()
        {
            compClass = typeof(CompScorchedGirl);
        }
    }
}
