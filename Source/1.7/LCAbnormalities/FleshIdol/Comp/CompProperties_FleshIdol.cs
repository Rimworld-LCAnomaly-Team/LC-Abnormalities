using System.Collections.Generic;
using System.Linq;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Hediffs;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FleshIdol
{
    /// <summary>T-09-79 血肉偶像组件属性。</summary>
    public class CompProperties_FleshIdol : CompProperties_AbnormalityTool
    {
        public int minSafeSeconds = 20;
        public int maxSafeSeconds = 80;
        public int explosionSeconds = 90;
        public int healPulseIntervalSeconds = 3;
        public float healAmountPerPulse = 4.5f;
        public float mentalHealPerPulse = 0.18f;
        public float earlyStopBlackDamage = 45f;
        public float earlyStopWhiteDamage = 30f;
        public float explosionMapWhiteDamage = 35f;
        public float explosionMapBlackDamage = 20f;
        public float explosionUserWhiteDamage = 120f;
        public float explosionUserBlackDamage = 80f;
        public int postExplosionCooldownTicks = 15000;

        public CompProperties_FleshIdol()
        {
            compClass = typeof(CompFleshIdol);
        }
    }
}
