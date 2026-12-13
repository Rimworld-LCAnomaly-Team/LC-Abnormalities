using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    public class LC_BigBirdPawn : LC_StandardEntityPawn
    {
        private bool facingWest;

        public CompBigBird BigBirdComp => EntityComp as CompBigBird;

        public bool IsFacingLeft => facingWest;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override string CurrentBodyTexPath =>
            BigBirdComp?.IsBitingPose == true
                ? "Things/Pawn/BigBird/BigBird_Bite"
                : "Things/Pawn/BigBird/BigBird";

        public override Vector2 CurrentBodyDrawSize => new Vector2(3.55f, 3.55f);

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

        public void PlayMindAttackAnimation()
        {
            if (BigBirdDefOf.BigBird_MindAttack != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(BigBirdDefOf.BigBird_MindAttack);
            }
        }

        public void PlayAttractAnimation()
        {
            if (BigBirdDefOf.BigBird_Attract != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(BigBirdDefOf.BigBird_Attract);
            }
        }

        public void PlayDeadshotAnimation()
        {
            if (BigBirdDefOf.BigBird_Deadshot != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(BigBirdDefOf.BigBird_Deadshot);
            }
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompBigBird comp = BigBirdComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                if (comp != null && comp.IsPerformingMindAttack)
                {
                    desired = BigBirdDefOf.BigBird_MindAttack;
                }
                else if (IsWanderingInRoom)
                {
                    desired = BigBirdDefOf.BigBird_Walk;
                }
                else if (comp?.IsBeingStudiedNow == true || comp?.HoldingPlaformTargetComp?.BoundTerminal?.IsStudySessionActive == true)
                {
                    desired = BigBirdDefOf.BigBird_Work;
                }
                else
                {
                    desired = BigBirdDefOf.BigBird_Idle;
                }
            }
            else if (comp != null && comp.IsPerformingDeadshot)
            {
                desired = BigBirdDefOf.BigBird_Deadshot;
            }
            else if (comp != null && comp.IsPerformingAttract)
            {
                desired = BigBirdDefOf.BigBird_Attract;
            }
            else
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? BigBirdDefOf.BigBird_Walk
                    : BigBirdDefOf.BigBird_Idle;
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
            CompBigBird comp = BigBirdComp;
            if (comp != null)
            {
                if ((comp.IsPerformingDeadshot || comp.IsPerformingAttract) && pather?.Moving == true)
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
            Scribe_Values.Look(ref facingWest, "bbFacingWest", false);
        }
    }
}
