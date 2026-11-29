using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.HeartOfAspiration
{
    [DefOf]
    public static class HeartOfAspirationVfxDefOf
    {
        public static ThingDef LC_HeartBearerAuraFX;
        public static ThingDef LC_HeartPulseWaveFX;

        static HeartOfAspirationVfxDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(HeartOfAspirationVfxDefOf));
        }
    }
}
