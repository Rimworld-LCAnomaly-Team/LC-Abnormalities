using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    public class CompProperties_AbilitySolemnLamentRequiem : CompProperties_AbilityEffect
    {
        public FloatRange volleyDamageRange = new FloatRange(7f, 10f);
        public FloatRange finaleDamageRange = new FloatRange(18f, 24f);
        public float finaleRadius = 3.0f;
        public float armorPenetration = 0.48f;

        public CompProperties_AbilitySolemnLamentRequiem()
        {
            compClass = typeof(CompAbilityEffect_SolemnLamentRequiem);
        }
    }
}
