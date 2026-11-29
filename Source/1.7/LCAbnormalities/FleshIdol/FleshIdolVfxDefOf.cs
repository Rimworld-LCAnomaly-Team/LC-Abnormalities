using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FleshIdol
{
    [DefOf]
    public static class FleshIdolVfxDefOf
    {
        public static ThingDef LC_FleshIdolPrayerAuraFX;
        public static ThingDef LC_FleshIdolMiracleWaveFX;
        public static ThingDef LC_FleshIdolHealMoteFX;

        static FleshIdolVfxDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(FleshIdolVfxDefOf));
        }
    }
}
