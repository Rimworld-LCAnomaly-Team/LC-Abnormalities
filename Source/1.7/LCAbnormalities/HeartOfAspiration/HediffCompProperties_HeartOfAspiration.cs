using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.HeartOfAspiration
{
    public class HediffCompProperties_HeartOfAspiration : HediffCompProperties
    {
        public HediffCompProperties_HeartOfAspiration()
        {
            compClass = typeof(HediffComp_HeartOfAspiration);
        }
    }
}
