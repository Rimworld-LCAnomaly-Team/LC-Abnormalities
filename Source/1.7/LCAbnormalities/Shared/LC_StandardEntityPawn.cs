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

        protected override void Tick()
        {
            CompAbnormalityHoldingPlatformTarget holdTarget = GetComp<CompAbnormalityHoldingPlatformTarget>();
            if (holdTarget != null && holdTarget.CurrentlyContainedInRoom)
            {
                TickHolded();
                base.Tick();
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
