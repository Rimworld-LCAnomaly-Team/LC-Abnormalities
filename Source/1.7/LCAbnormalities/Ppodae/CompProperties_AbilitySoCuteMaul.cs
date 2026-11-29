using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Ppodae
{
    public class CompProperties_AbilitySoCuteMaul : CompProperties_AbilityEffect
    {
        public float maulRadius = 2.8f;
        public FloatRange slashDamageRange = new FloatRange(7f, 10f);
        public FloatRange slamDamageRange = new FloatRange(18f, 24f);
        public float armorPenetration = 0.34f;

        public CompProperties_AbilitySoCuteMaul()
        {
            compClass = typeof(CompAbilityEffect_SoCuteMaul);
        }
    }
}
