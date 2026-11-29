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
    /// <summary>
    /// F-01-37 冰雪女皇实体 Pawn：由 11 部件 Spine 渲染树与 7 组 AnimationDef 驱动。
    /// </summary>
    public class LC_SnowQueenPawn : LC_StandardEntityPawn, IThingHolder
    {
        public CompSnowQueen SnowComp => EntityComp as CompSnowQueen;

        public new void GetChildHolders(List<IThingHolder> outChildren)
        {
            base.GetChildHolders(outChildren);
            if (SnowComp != null)
            {
                outChildren.Add(SnowComp);
            }
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public override void TickHolded()
        {
            base.TickHolded();
            UpdateAnimation();
        }

        protected override void Tick()
        {
            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            AnimationDef desired;
            switch (SnowComp?.CurrentAnimPhase ?? SnowQueenAnimPhase.Idle)
            {
                case SnowQueenAnimPhase.KissFirst:
                    desired = SnowQueenDefOf.SnowQueen_KissFirst;
                    break;
                case SnowQueenAnimPhase.KissSecond:
                    desired = SnowQueenDefOf.SnowQueen_KissSecond;
                    break;
                case SnowQueenAnimPhase.KissThird:
                    desired = SnowQueenDefOf.SnowQueen_KissThird;
                    break;
                case SnowQueenAnimPhase.Duel:
                    desired = SnowQueenDefOf.SnowQueen_Duel;
                    break;
                case SnowQueenAnimPhase.DuelWin:
                    desired = SnowQueenDefOf.SnowQueen_DuelWin;
                    break;
                case SnowQueenAnimPhase.Work:
                    desired = SnowQueenDefOf.SnowQueen_Work;
                    break;
                case SnowQueenAnimPhase.Idle:
                default:
                    desired = SnowQueenDefOf.SnowQueen_Idle;
                    break;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }
    }
}
