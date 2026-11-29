using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.PunishingBird
{
    public class CompProperties_PunishingBird : CompProperties_LCAbnormality
    {
        public int calmRoamDurationTicks = 2700;
        public int peckIntervalTicks = 90;

        public CompProperties_PunishingBird()
        {
            compClass = typeof(CompPunishingBird);
        }
    }
}
