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
    /// <summary>保持“冰雪女皇的亲吻”随行冰晶碎瓣视觉特效同步存在与消散。</summary>
    public class HediffComp_SnowQueenKiss : HediffComp
    {
        public override void CompPostPostAdd(DamageInfo? dinfo)
        {
            base.CompPostPostAdd(dinfo);
            SnowQueenVfxUtility.EnsureFirstKissMark(Pawn);
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (Pawn != null && Pawn.Spawned && Pawn.IsHashIntervalTick(30))
            {
                SnowQueenVfxUtility.EnsureFirstKissMark(Pawn);
            }
        }
    }
}
