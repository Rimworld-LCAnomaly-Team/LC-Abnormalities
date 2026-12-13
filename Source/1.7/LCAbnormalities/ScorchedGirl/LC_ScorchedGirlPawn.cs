using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    public class LC_ScorchedGirlPawn : LC_StandardEntityPawn
    {
        private bool facingWest = false;

        public CompScorchedGirl ScorchedComp => EntityComp as CompScorchedGirl;

        public bool IsFacingLeft => facingWest;

        public override string CurrentBodyTexPath =>
            LCComp?.Escaped == true
                ? "Things/Pawn/ScorchedGirl/ScorchedGirl_Ignited"
                : "Things/Pawn/ScorchedGirl/ScorchedGirl";

        public override Vector2 CurrentBodyDrawSize => new Vector2(1.75f, 1.75f);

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

            CompScorchedGirl comp = ScorchedComp;
            AnimationDef desired;
            if (comp != null && comp.IsPrimingDetonation)
            {
                desired = ScorchedGirlDefOf.ScorchedGirl_Attack;
            }
            else if (comp != null && comp.Escaped)
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? ScorchedGirlDefOf.ScorchedGirl_Walk
                    : ScorchedGirlDefOf.ScorchedGirl_Work;
            }
            else if (IsWanderingInRoom)
            {
                desired = ScorchedGirlDefOf.ScorchedGirl_Walk;
            }
            else if (comp != null && (comp.IsBeingStudiedNow || comp.QliphothCountCurrent <= 1))
            {
                desired = ScorchedGirlDefOf.ScorchedGirl_Work;
            }
            else
            {
                desired = ScorchedGirlDefOf.ScorchedGirl_Idle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }

        public override void TickHolded()
        {
            facingWest = false;
            base.TickHolded();
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompScorchedGirl comp = ScorchedComp;
            if (comp != null && comp.Escaped && Spawned && !Dead)
            {
                UpdateHorizontalFacing();
            }
            else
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
            Scribe_Values.Look(ref facingWest, "sgFacingWest", false);
        }
    }
}
