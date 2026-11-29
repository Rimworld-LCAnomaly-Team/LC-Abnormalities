using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Schadenfreude
{
    public class CompProperties_Schadenfreude : CompProperties_LCAbnormality
    {
        public int watchedWorkDropTicks = 210;
        public int attackCooldownTicks = 65;
        public int spinCooldownTicks = 260;
        public int transformDurationTicks = 38;
        public int drillAttackDurationTicks = 48;
        public int sawWindupTicks = 50;
        public int sawSpinDurationTicks = 180;
        public int sawRetractTicks = 36;
        public float spinDamage = 22f;
        public float spinRadius = 3.2f;

        public CompProperties_Schadenfreude()
        {
            compClass = typeof(CompSchadenfreude);
        }
    }
}
