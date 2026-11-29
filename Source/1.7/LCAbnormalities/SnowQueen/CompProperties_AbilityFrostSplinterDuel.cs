using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    public class CompProperties_AbilityFrostSplinterDuel : CompProperties_AbilityEffect
    {
        public float burstRadius = 3.2f;
        public FloatRange lanceDamageRange = new FloatRange(16f, 22f);
        public FloatRange shatterDamageRange = new FloatRange(22f, 28f);
        public float armorPenetration = 0.42f;

        public CompProperties_AbilityFrostSplinterDuel()
        {
            compClass = typeof(CompAbilityEffect_FrostSplinterDuel);
        }
    }
}
