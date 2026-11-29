using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.VoidDream
{
    public class CompProperties_AbilityVoidDreamLullaby : CompProperties_AbilityEffect
    {
        public float burstRadius = 4.2f;
        public FloatRange sleepDamageRange = new FloatRange(14f, 19f);
        public FloatRange nightmareDamageRange = new FloatRange(18f, 24f);
        public float armorPenetration = 0.34f;

        public CompProperties_AbilityVoidDreamLullaby()
        {
            compClass = typeof(CompAbilityEffect_VoidDreamLullaby);
        }
    }
}
