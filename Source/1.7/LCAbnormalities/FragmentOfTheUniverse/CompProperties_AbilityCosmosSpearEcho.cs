using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class CompProperties_AbilityCosmosSpearEcho : CompProperties_AbilityEffect
    {
        public float echoRadius = 3.2f;
        public FloatRange pierceDamageRange = new FloatRange(14f, 19f);
        public FloatRange echoDamageRange = new FloatRange(18f, 24f);
        public float armorPenetration = 0.35f;

        public CompProperties_AbilityCosmosSpearEcho()
        {
            compClass = typeof(CompAbilityEffect_CosmosSpearEcho);
        }
    }
}
