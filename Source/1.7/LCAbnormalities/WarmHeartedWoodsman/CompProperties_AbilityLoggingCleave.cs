using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class CompProperties_AbilityLoggingCleave : CompProperties_AbilityEffect
    {
        public float cleaveRadius = 2.8f;
        public FloatRange openerDamageRange = new FloatRange(16f, 22f);
        public FloatRange executeDamageRange = new FloatRange(32f, 42f);
        public float armorPenetration = 0.45f;

        public CompProperties_AbilityLoggingCleave()
        {
            compClass = typeof(CompAbilityEffect_LoggingCleave);
        }
    }
}
