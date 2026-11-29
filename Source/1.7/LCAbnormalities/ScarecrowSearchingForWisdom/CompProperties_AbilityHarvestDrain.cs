using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class CompProperties_AbilityHarvestDrain : CompProperties_AbilityEffect
    {
        public float drainRadius = 2.8f;
        public FloatRange openerDamageRange = new FloatRange(14f, 20f);
        public FloatRange siphonDamageRange = new FloatRange(12f, 17f);
        public float armorPenetration = 0.42f;

        public CompProperties_AbilityHarvestDrain()
        {
            compClass = typeof(CompAbilityEffect_HarvestDrain);
        }
    }
}
