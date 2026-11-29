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
    /// <summary>受“霜之碎片”寒气迟缓期间持续散发淡蓝冰雾微粒。</summary>
    public class HediffComp_FrostSlowVfx : HediffComp
    {
        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (Pawn == null || !Pawn.Spawned || Pawn.Map == null || Pawn.Map.flecks == null || !Pawn.IsHashIntervalTick(18))
            {
                return;
            }

            Vector3 pos = Pawn.DrawPos + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.15f, 0.35f));
            if (pos.ToIntVec3().InBounds(Pawn.Map))
            {
                FleckMaker.ThrowDustPuffThick(pos, Pawn.Map, Rand.Range(0.5f, 0.85f), new Color(0.62f, 0.92f, 1.0f, 0.45f));
            }
        }
    }
}
