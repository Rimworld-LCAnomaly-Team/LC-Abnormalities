using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    public class CompProperties_AbilityLampSalvation : CompProperties_AbilityEffect
    {
        public float pulseRadius = 5.5f;
        public float slamRadius = 3.2f;
        public FloatRange pulseDamageRange = new FloatRange(16f, 22f);
        public FloatRange slamDamageRange = new FloatRange(36f, 48f);
        public float armorPenetration = 0.45f;

        public CompProperties_AbilityLampSalvation()
        {
            compClass = typeof(CompAbilityEffect_LampSalvation);
        }
    }
}
