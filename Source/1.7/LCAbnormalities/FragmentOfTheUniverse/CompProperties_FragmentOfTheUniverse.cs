using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public class CompProperties_FragmentOfTheUniverse : CompProperties_LCAbnormality
    {
        public float normalDropChance = 0.50f;
        public float badDropChance = 0.70f;
        public int transformTicks = 90;
        public int attackAnimTicks = 44;
        public int singStartTicks = 42;
        public int singDurationTicks = 132;
        public int singCooldownTicks = 240;
        public float singRadius = 7.5f;
        public float singWhiteDamageMin = 4f;
        public float singWhiteDamageMax = 6f;

        public CompProperties_FragmentOfTheUniverse()
        {
            compClass = typeof(CompFragmentOfTheUniverse);
        }
    }
}
