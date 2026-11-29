using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    public class CompProperties_AbilityFourthMatchIgnition : CompProperties_AbilityEffect
    {
        public float burnRadius = 3.8f;
        public FloatRange directDamageRange = new FloatRange(16f, 22f);
        public FloatRange explosionDamageRange = new FloatRange(20f, 28f);
        public float armorPenetration = 0.38f;

        public CompProperties_AbilityFourthMatchIgnition()
        {
            compClass = typeof(CompAbilityEffect_FourthMatchIgnition);
        }
    }
}
