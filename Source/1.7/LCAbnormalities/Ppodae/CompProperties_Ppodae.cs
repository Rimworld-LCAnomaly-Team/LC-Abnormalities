using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Ppodae
{
    public class CompProperties_Ppodae : CompProperties_LCAbnormality
    {
        public float nonInstinctDropChance = 0.50f;
        public float frenzyAttackMinDmg = 16f;
        public float frenzyAttackMaxDmg = 24f;
        public int attackAnimTicks = 44;

        public CompProperties_Ppodae()
        {
            compClass = typeof(CompPpodae);
        }
    }
}
