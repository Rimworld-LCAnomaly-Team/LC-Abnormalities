using System.Collections.Generic;
using System.Linq;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>霜之碎片 E.G.O 长矛伤害处理器：命中存活单位时叠加冰霜迟缓状态并绽放霜裂特效。</summary>
    public class DamageWorker_FrostSplinter : LCAnomalyCore.DamageWorker.DamageWorker_FourColor
    {
        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);
            if (result.totalDamageDealt > 0f
                && victim is Pawn targetPawn
                && !targetPawn.Dead
                && SnowQueenDefOf.LC_FrostSlow != null)
            {
                LCAbnormalitiesHelper.ApplyOrRefreshHediff(targetPawn, SnowQueenDefOf.LC_FrostSlow, 1f);
                if (targetPawn.MapHeld != null && targetPawn.Spawned)
                {
                    SnowQueenVfxUtility.SpawnFrostSplinterHit(targetPawn.MapHeld, targetPawn.DrawPos);
                }
            }

            return result;
        }
    }
}
