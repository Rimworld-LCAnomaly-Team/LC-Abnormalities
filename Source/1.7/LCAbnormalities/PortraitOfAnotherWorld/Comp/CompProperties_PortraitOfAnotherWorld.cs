using System.Collections.Generic;
using System.Text;
using LCAbnormalities.Settings;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Defs;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Patch;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using PortraitHediffDefOf = PortraitOfAnotherWorld.Def.HediffDefOf;

namespace PortraitOfAnotherWorld.Comp
{
    public class CompProperties_PortraitOfAnotherWorld : CompProperties_AbnormalityTool
    {
        public float defaultTransferMultiplier = 1.15f;
        public float switchShockDamage = 10f;
        public float unbindShockDamage = 12f;
        public float substituteDeathWhiteShock = 20f;
        public float bondCollapseBlackDamage = 35f;

        public CompProperties_PortraitOfAnotherWorld()
        {
            compClass = typeof(CompPortraitOfAnotherWorld);
        }
    }
}
