using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    public class CompProperties_AbilityCrimsonScarBarrage : CompProperties_AbilityEffect
    {
        public FloatRange sickleDamageRange = new FloatRange(22f, 28f);
        public FloatRange shotDamageRange = new FloatRange(18f, 24f);
        public float armorPenetration = 0.50f;
        public float closeRangeThreshold = 3.5f;

        public CompProperties_AbilityCrimsonScarBarrage()
        {
            compClass = typeof(CompAbilityEffect_CrimsonScarBarrage);
        }
    }
}
