using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打手枪 E.G.O 伤害处理器：命中时有 18% 概率为射手恢复少量伤口与精神损伤，并生成葡萄汽水舒缓雾气特效。</summary>
    public class DamageWorker_SodaHeal : LCAnomalyCore.DamageWorker.DamageWorker_FourColor
    {
        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);
            if (result.totalDamageDealt > 0f
                && dinfo.Instigator is Pawn attacker
                && !attacker.Dead
                && Rand.Chance(0.18f))
            {
                LCAbnormalitiesHelper.HealInjuries(attacker, 2f);
                LCAbnormalitiesHelper.RestoreMentalHealth(attacker, 0.05f);
                WellCheersVfxUtility.SpawnHealMist(attacker);
            }

            return result;
        }
    }
}
