using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    public class CompProperties_AbilityMagicBulletBarrage : CompProperties_AbilityEffect
    {
        public float beamRange = 38f;
        public FloatRange mainDamageRange = new FloatRange(28f, 36f);
        public FloatRange portalDamageRange = new FloatRange(22f, 28f);
        public float armorPenetration = 0.80f;

        public CompProperties_AbilityMagicBulletBarrage()
        {
            compClass = typeof(CompAbilityEffect_MagicBulletBarrage);
        }
    }
}
