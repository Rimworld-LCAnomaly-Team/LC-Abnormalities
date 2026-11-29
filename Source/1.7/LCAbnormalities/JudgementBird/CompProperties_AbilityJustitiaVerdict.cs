using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    public class CompProperties_AbilityJustitiaVerdict : CompProperties_AbilityEffect
    {
        public float openingPaleDamage = 10f;
        public float sweepPaleDamage = 9f;
        public float stormTickPaleDamage = 4.5f;
        public float cleaveRadius = 2.8f;

        public CompProperties_AbilityJustitiaVerdict()
        {
            compClass = typeof(CompAbilityEffect_JustitiaVerdict);
        }
    }
}
