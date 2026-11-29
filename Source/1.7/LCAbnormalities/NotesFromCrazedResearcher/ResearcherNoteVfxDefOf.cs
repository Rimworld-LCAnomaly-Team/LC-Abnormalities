using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    [DefOf]
    public static class ResearcherNoteVfxDefOf
    {
        public static ThingDef LC_ResearcherNoteBearerAuraFX;
        public static ThingDef LC_ResearcherNoteBurstFX;
        public static ThingDef LC_ResearcherNoteGutsFX;

        static ResearcherNoteVfxDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ResearcherNoteVfxDefOf));
        }
    }
}
