using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    [DefOf]
    public static class OldBeliefVfxDefOf
    {
        public static ThingDef LC_OldBeliefOracleAuraFX;
        public static ThingDef LC_OldBeliefResultBurstFX;
        public static ThingDef LC_OldBeliefOrbTransferFX;

        static OldBeliefVfxDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(OldBeliefVfxDefOf));
        }
    }
}
