using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using PortraitOfAnotherWorld.Comp;
using Verse;

namespace PortraitOfAnotherWorld.Comp
{
    public class HediffCompProperties_PortraitLink : HediffCompProperties
    {
        public bool isProtected;

        public HediffCompProperties_PortraitLink()
        {
            compClass = typeof(HediffComp_PortraitLink);
        }
    }
}
