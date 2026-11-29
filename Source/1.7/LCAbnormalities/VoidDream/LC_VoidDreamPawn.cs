using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    /// <summary>虚空之梦实体类：驱动绵羊/变身/公鸡多部件动画与水平朝向追踪。</summary>
    public class LC_VoidDreamPawn : LC_StandardEntityPawn
    {
        private bool facingWest = false;

        public CompVoidDream DreamComp => EntityComp as CompVoidDream;

        public bool IsFacingLeft => facingWest;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override string CurrentBodyTexPath =>
            DreamComp?.ShowRoosterRig == true
                ? "Things/Pawn/VoidDream/VoidDream_Rooster"
                : "Things/Pawn/VoidDream/VoidDream_Sheep";

        public override Vector2 CurrentBodyDrawSize =>
            DreamComp?.ShowRoosterRig == true
                ? new Vector2(2.65f, 2.65f)
                : new Vector2(2.40f, 2.40f);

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

        public void PlayTransformAnimation()
        {
            if (VoidDreamDefOf.VoidDream_Transform != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(VoidDreamDefOf.VoidDream_Transform);
            }
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompVoidDream comp = DreamComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = VoidDreamDefOf.VoidDream_SheepIdle;
            }
            else if (comp != null && comp.IsTransforming)
            {
                desired = VoidDreamDefOf.VoidDream_Transform;
            }
            else if (comp != null && comp.IsRoosterForm)
            {
                switch (comp.CurrentCrowPhase)
                {
                    case VoidDreamCrowPhase.Start:
                        desired = VoidDreamDefOf.VoidDream_RoosterCrowStart;
                        break;
                    case VoidDreamCrowPhase.Loop:
                        desired = VoidDreamDefOf.VoidDream_RoosterCrowLoop;
                        break;
                    case VoidDreamCrowPhase.End:
                        desired = VoidDreamDefOf.VoidDream_RoosterCrowEnd;
                        break;
                    default:
                        bool roosterMoving = Spawned && pather?.Moving == true;
                        desired = roosterMoving
                            ? VoidDreamDefOf.VoidDream_RoosterWalk
                            : VoidDreamDefOf.VoidDream_RoosterIdle;
                        break;
                }
            }
            else
            {
                bool sheepMoving = Spawned && pather?.Moving == true;
                desired = sheepMoving
                    ? VoidDreamDefOf.VoidDream_SheepWalk
                    : VoidDreamDefOf.VoidDream_SheepIdle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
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
            facingWest = false;
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompVoidDream comp = DreamComp;
            if (comp != null)
            {
                if ((comp.IsTransforming || comp.IsCrowing) && pather?.Moving == true)
                {
                    pather.StopDead();
                }

                if (comp.Escaped && Spawned && !Dead)
                {
                    UpdateHorizontalFacing();
                }
                else if (!comp.Escaped)
                {
                    facingWest = false;
                }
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
            Scribe_Values.Look(ref facingWest, "vdFacingWest", false);
        }
    }
}
