using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>通用标准异想体 Pawn 基类：自动处理非出逃化蛋、出逃转移与动态贴图接口。</summary>
    public class LC_StandardEntityPawn : LC_EntityBasePawn, ILCDynamicSpritePawn
    {
        public CompLCAbnormality LCComp => EntityComp as CompLCAbnormality;

        public virtual string CurrentBodyTexPath =>
            kindDef?.lifeStages?.Count > 0 ? kindDef.lifeStages[0]?.bodyGraphicData?.texPath : null;

        public virtual Vector2 CurrentBodyDrawSize =>
            kindDef?.lifeStages?.Count > 0 && kindDef.lifeStages[0]?.bodyGraphicData != null
                ? kindDef.lifeStages[0].bodyGraphicData.drawSize
                : new Vector2(1.6f, 1.6f);

        public virtual bool ShouldFlipWest => true;

        // 室内漫步只驱动表现，不进入出逃状态。沿纵轴走或停下时保留上一次水平朝向。
        internal bool IsWanderingInRoom => CurJobDef == RimWorld.JobDefOf.GotoWander
            && pather?.Moving == true && IsContainedInRoom
            && LCComp?.HoldingPlaformTargetComp?.BoundTerminal?.IsStudySessionActive == false;

        internal bool RoomFacingWest { get; private set; }

        protected override void Tick()
        {
            CompAbnormalityHoldingPlatformTarget holdTarget = GetComp<CompAbnormalityHoldingPlatformTarget>();
            if (holdTarget != null && holdTarget.CurrentlyContainedInRoom)
            {
                TickHolded();
                base.Tick();
                if (!Spawned || holdTarget.BoundTerminal?.IsStudySessionActive != false)
                {
                    RoomFacingWest = false;
                }
                else if (IsWanderingInRoom && pather.nextCell.IsValid && pather.nextCell.x != Position.x)
                {
                    RoomFacingWest = pather.nextCell.x < Position.x;
                }
                return;
            }

            CompLCAbnormality comp = LCComp;
            if (Spawned && CarriedBy == null && comp != null)
            {
                if (!comp.Props.allowRoamingOutsideContainment)
                {
                    comp.Notify_Escaped();
                    return;
                }

                if (!comp.Escaped)
                {
                    comp.HoldingPlaformTargetComp?.Escape();
                }
            }

            comp?.TickBreached();
            if (Destroyed)
            {
                return;
            }
            base.Tick();
        }

        public override void TickHolded()
        {
            base.TickHolded();
            LCComp?.TickContained();
        }
    }
}
