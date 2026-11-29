using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    public class CompProperties_AbilityBeakBarrage : CompProperties_AbilityEffect
    {
        public FloatRange pelletDamageRange = new FloatRange(4f, 6f);
        public FloatRange mawDamageRange = new FloatRange(14f, 19f);
        public float mawRadius = 2.5f;
        public float armorPenetration = 0.32f;

        public CompProperties_AbilityBeakBarrage()
        {
            compClass = typeof(CompAbilityEffect_BeakBarrage);
        }
    }
}
