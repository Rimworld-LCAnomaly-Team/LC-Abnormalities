using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Schadenfreude
{
    public class CompProperties_AbilityGazeSawstorm : CompProperties_AbilityEffect
    {
        public float slashRadius = 2.6f;
        public FloatRange openerDamageRange = new FloatRange(12f, 16f);
        public FloatRange tickDamageRange = new FloatRange(6f, 9f);
        public FloatRange finisherDamageRange = new FloatRange(18f, 25f);
        public float armorPenetration = 0.42f;

        public CompProperties_AbilityGazeSawstorm()
        {
            compClass = typeof(CompAbilityEffect_GazeSawstorm);
        }
    }
}
