using NothingThere.Util;
using RimWorld;
using Verse;

namespace NothingThere.Comp
{
    public class HediffCompProperties_MimicrySuitRegen : HediffCompProperties
    {
        public int intervalTicks = 180;
        public float healAmount = 1.2f;

        public HediffCompProperties_MimicrySuitRegen()
        {
            compClass = typeof(HediffComp_MimicrySuitRegen);
        }
    }
}
