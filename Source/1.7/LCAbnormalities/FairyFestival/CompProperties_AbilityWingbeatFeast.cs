using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FairyFestival
{
    public class CompProperties_AbilityWingbeatFeast : CompProperties_AbilityEffect
    {
        public float feastRadius = 2.8f;
        public FloatRange slashDamageRange = new FloatRange(7f, 10f);
        public FloatRange feastDamageRange = new FloatRange(14f, 18f);
        public float armorPenetration = 0.26f;
        public float healAmount = 8f;

        public CompProperties_AbilityWingbeatFeast()
        {
            compClass = typeof(CompAbilityEffect_WingbeatFeast);
        }
    }
}
