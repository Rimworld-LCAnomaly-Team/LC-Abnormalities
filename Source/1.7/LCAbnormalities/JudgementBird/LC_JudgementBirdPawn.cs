using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟实体 Pawn：驱动四套 Spine 烘焙动画（Standing / Seeing / Walk / Judgement）与左右朝向同步。</summary>
    public class LC_JudgementBirdPawn : LC_StandardEntityPawn
    {
        private bool facingWest;

        public CompJudgementBird JudgeComp => EntityComp as CompJudgementBird;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public bool IsFacingLeft => IsHeldOnPlatform ? RoomFacingWest : facingWest && JudgeComp?.Escaped == true;

        public bool IsBigScaleVisible => JudgeComp?.IsBigScaleVisible == true;

        public override string CurrentBodyTexPath =>
            JudgeComp?.IsJudging == true
                ? "Things/Pawn/JudgementBird/JudgementBird_Judging"
                : "Things/Pawn/JudgementBird/JudgementBird";

        public override Vector2 CurrentBodyDrawSize => new Vector2(3.40f, 3.40f);

        public void FaceToward(IntVec3 targetCell)
        {
            if (targetCell.IsValid)
            {
                if (targetCell.x < Position.x)
                {
                    facingWest = true;
                }
                else if (targetCell.x > Position.x)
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

        public override void TickHolded()
        {
            base.TickHolded();
            facingWest = false;
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompJudgementBird comp = JudgeComp;
            if (comp != null)
            {
                if (comp.IsJudging && pather?.Moving == true)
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
            if (JudgeComp?.IsJudging == true)
            {
                return;
            }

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

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompJudgementBird comp = JudgeComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = IsWanderingInRoom
                    ? JudgementBirdDefOf.JudgementBird_Walk
                    : comp?.IsBeingStudiedNow == true
                        ? JudgementBirdDefOf.JudgementBird_Seeing
                        : JudgementBirdDefOf.JudgementBird_Standing;
            }
            else if (comp != null && comp.IsJudging)
            {
                desired = JudgementBirdDefOf.JudgementBird_Judgement;
            }
            else
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? JudgementBirdDefOf.JudgementBird_Walk
                    : JudgementBirdDefOf.JudgementBird_Standing;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }
    }
}
