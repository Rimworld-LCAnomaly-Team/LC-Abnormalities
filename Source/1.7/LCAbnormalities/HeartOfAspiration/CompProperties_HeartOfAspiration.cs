using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.HeartOfAspiration
{
    public class CompProperties_HeartOfAspiration : CompProperties_AbnormalityTool
    {
        public int restlessSeconds = 45;
        public int berserkSeconds = 60;
        public int heartbeatIntervalSeconds = 5;

        public CompProperties_HeartOfAspiration()
        {
            compClass = typeof(CompHeartOfAspiration);
        }
    }
}
