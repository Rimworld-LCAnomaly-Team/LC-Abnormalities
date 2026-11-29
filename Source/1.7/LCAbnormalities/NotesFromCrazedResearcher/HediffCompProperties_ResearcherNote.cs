using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    public class HediffCompProperties_ResearcherNote : HediffCompProperties
    {
        public float maxCumulativeDamage = 60f;
        public float studySuccessRateBonus = 0.10f;

        public HediffCompProperties_ResearcherNote()
        {
            compClass = typeof(HediffComp_ResearcherNote);
        }
    }
}
