using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.AllAroundHelper
{
    public class CompProperties_AbilityGrinderMk4Rush : CompProperties_AbilityEffect
    {
        public float shredRadius = 2.5f;
        public FloatRange openerDamageRange = new FloatRange(12f, 16f);
        public FloatRange pulseDamageRange = new FloatRange(6f, 9f);
        public FloatRange finaleDamageRange = new FloatRange(18f, 24f);
        public float armorPenetration = 0.42f;

        public CompProperties_AbilityGrinderMk4Rush()
        {
            compClass = typeof(CompAbilityEffect_GrinderMk4Rush);
        }
    }
}
