using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    public class CompProperties_AbilitySodaSplash : CompProperties_AbilityEffect
    {
        public float splashRadius = 4.0f;
        public FloatRange shotDamageRange = new FloatRange(10f, 14f);
        public FloatRange splashDamageRange = new FloatRange(14f, 18f);
        public float armorPenetration = 0.25f;
        public float healAmount = 7f;

        public CompProperties_AbilitySodaSplash()
        {
            compClass = typeof(CompAbilityEffect_SodaSplash);
        }
    }
}
