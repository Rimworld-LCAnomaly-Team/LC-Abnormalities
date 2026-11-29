using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    public class CompProperties_AbilityPenitenceAbsolution : CompProperties_AbilityEffect
    {
        public float absolutionRadius = 3.8f;
        public FloatRange smiteDamageRange = new FloatRange(10f, 14f);
        public FloatRange sanctumDamageRange = new FloatRange(14f, 18f);
        public float armorPenetration = 0.28f;
        public float healAmount = 10f;

        public CompProperties_AbilityPenitenceAbsolution()
        {
            compClass = typeof(CompAbilityEffect_PenitenceAbsolution);
        }
    }
}
