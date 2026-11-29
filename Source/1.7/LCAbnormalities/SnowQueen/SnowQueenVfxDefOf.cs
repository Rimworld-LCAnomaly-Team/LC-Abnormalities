using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    [DefOf]
    public static class SnowQueenVfxDefOf
    {
        public static ThingDef LC_SnowQueenFrozenPrisonFX;
        public static ThingDef LC_SnowQueenFirstKissMarkFX;
        public static ThingDef LC_SnowQueenFrostBurstFX;
        public static ThingDef LC_SnowQueenIceDeathFX;
        public static ThingDef LC_FrostSplinterSkillRunnerFX;

        static SnowQueenVfxDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(SnowQueenVfxDefOf));
        }
    }
}
