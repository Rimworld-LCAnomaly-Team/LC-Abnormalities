using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    public class CompProperties_AbilityHeavenImpale : CompProperties_AbilityEffect
    {
        public float pierceRange = 6.8f;
        public float eruptionRadius = 3.2f;
        public FloatRange lanceDamageRange = new FloatRange(20f, 28f);
        public FloatRange spireDamageRange = new FloatRange(34f, 44f);
        public float armorPenetration = 0.50f;

        public CompProperties_AbilityHeavenImpale()
        {
            compClass = typeof(CompAbilityEffect_HeavenImpale);
        }
    }
}
