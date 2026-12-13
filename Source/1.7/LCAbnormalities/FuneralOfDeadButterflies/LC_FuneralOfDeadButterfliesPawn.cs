using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>亡蝶葬仪实体 Pawn：管理多姿态动画状态切换与水平朝向锁定。</summary>
    public class LC_FuneralOfDeadButterfliesPawn : LC_StandardEntityPawn, ILCDirectRangedAttack
    {
        private bool facingWest;

        public float RangedAttackRange(Thing target) => FuneralComp?.PropsFuneral.salvoRange ?? 0f;

        public CompFuneralOfDeadButterflies FuneralComp => EntityComp as CompFuneralOfDeadButterflies;

        public bool IsFacingLeft => facingWest;

        public override string CurrentBodyTexPath =>
            FuneralComp?.IsCoffinOpen == true
                ? "Things/Pawn/FuneralOfDeadButterflies/FuneralOfDeadButterflies_Open"
                : "Things/Pawn/FuneralOfDeadButterflies/FuneralOfDeadButterflies";

        public override Vector2 CurrentBodyDrawSize => new Vector2(2.35f, 2.35f);

        public void FaceCellHorizontal(IntVec3 cell)
        {
            rotationTracker?.FaceCell(cell);
            if (Spawned && cell.IsValid)
            {
                if (cell.x < Position.x)
                {
                    facingWest = true;
                }
                else if (cell.x > Position.x)
                {
                    facingWest = false;
                }
            }
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompFuneralOfDeadButterflies comp = FuneralComp;
            AnimationDef desired;

            if (comp == null || !comp.Escaped)
            {
                desired = (comp != null && comp.IsBeingStudiedNow)
                    ? FuneralAnimationDefOf.Funeral_Work
                    : FuneralAnimationDefOf.Funeral_Idle;
            }
            else if (comp.IsCoffinOpen)
            {
                switch (comp.CoffinPhase)
                {
                    case FuneralCoffinPhase.Opening:
                        desired = FuneralAnimationDefOf.Funeral_CoffinOpen;
                        break;
                    case FuneralCoffinPhase.Closing:
                        desired = FuneralAnimationDefOf.Funeral_CoffinClose;
                        break;
                    case FuneralCoffinPhase.Loop:
                    default:
                        desired = FuneralAnimationDefOf.Funeral_CoffinLoop;
                        break;
                }
            }
            else if (comp.IsPlayingAttackAnim)
            {
                desired = FuneralAnimationDefOf.Funeral_Attack;
            }
            else
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? FuneralAnimationDefOf.Funeral_Walk
                    : FuneralAnimationDefOf.Funeral_SideIdle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }

        public override void TickHolded()
        {
            base.TickHolded();
            facingWest = false;
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompFuneralOfDeadButterflies comp = FuneralComp;
            if (comp != null && comp.Escaped && Spawned && !Dead)
            {
                UpdateHorizontalFacing();
            }
            else if (comp != null && !comp.Escaped)
            {
                facingWest = false;
            }

            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }

        private void UpdateHorizontalFacing()
        {
            if (pather != null && pather.Moving && pather.nextCell.IsValid)
            {
                if (pather.nextCell.x < Position.x)
                {
                    facingWest = true;
                    return;
                }
                if (pather.nextCell.x > Position.x)
                {
                    facingWest = false;
                    return;
                }
            }

            if (Rotation == Rot4.West)
            {
                facingWest = true;
            }
            else if (Rotation == Rot4.East)
            {
                facingWest = false;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref facingWest, "fdbFacingWest", defaultValue: false);
        }
    }
}
