using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    public class CompProperties_FairyFestival : CompProperties_LCAbnormality
    {
        public HediffDef careHediffDef;
        public float goodHealAmount = 14f;
        public float goodMentalRestore = 0.25f;
        public float normalHealAmount = 8f;
        public float normalMentalRestore = 0.15f;
        public float badNibbleRedDamage = 6f;

        public CompProperties_FairyFestival()
        {
            compClass = typeof(CompFairyFestival);
        }
    }
}
