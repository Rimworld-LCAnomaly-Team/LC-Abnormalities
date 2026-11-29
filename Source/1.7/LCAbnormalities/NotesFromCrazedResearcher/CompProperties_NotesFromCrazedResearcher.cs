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
    public class CompProperties_NotesFromCrazedResearcher : CompProperties_AbnormalityTool
    {
        public int minSafeReturnTicks = 1800;
        public float maxCumulativeDamage = 60f;
        public float explosionRadius = 6.0f;
        public int explosionRedDamage = 35;

        public CompProperties_NotesFromCrazedResearcher()
        {
            compClass = typeof(CompNotesFromCrazedResearcher);
        }
    }
}
