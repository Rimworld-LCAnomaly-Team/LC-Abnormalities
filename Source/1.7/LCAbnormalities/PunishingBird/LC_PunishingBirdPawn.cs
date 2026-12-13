using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.PunishingBird
{
    public class LC_PunishingBirdPawn : LC_StandardEntityPawn, ILCFourColorDynamicResistance, ILCMeleeAnimation
    {
        private bool facingWest = false;

        public CompPunishingBird BirdComp => EntityComp as CompPunishingBird;

        public bool IsFacingLeft => facingWest;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override string CurrentBodyTexPath =>
            BirdComp?.IsEnraged == true
                ? "Things/Pawn/PunishingBird/PunishingBird_Enraged"
                : "Things/Pawn/PunishingBird/PunishingBird";

        public override Vector2 CurrentBodyDrawSize =>
            BirdComp?.IsEnraged == true
                ? new Vector2(2.2f, 2.2f)
                : new Vector2(1.25f, 1.25f);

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

        public void PlayPeckAnimation()
        {
            if (PunishingBirdDefOf.PunishingBird_Peck != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(PunishingBirdDefOf.PunishingBird_Peck);
            }
        }

        public void PlayEnragedAttackAnimation()
        {
            if (PunishingBirdDefOf.PunishingBird_EnragedAttack != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(PunishingBirdDefOf.PunishingBird_EnragedAttack);
            }
        }

        public bool TryPlayMeleeAnimation(Thing target)
        {
            if (IsHeldOnPlatform || LCComp?.Escaped != true) return false;
            if (BirdComp.IsPecking || BirdComp.IsPerformingMawAttack) return true;
            FaceCellHorizontal(target.Position);
            return TryPlayMeleePose(BirdComp.IsEnraged
                ? PunishingBirdDefOf.PunishingBird_EnragedAttack
                : PunishingBirdDefOf.PunishingBird_Peck);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompPunishingBird comp = BirdComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                if (comp != null && comp.IsBeingStudiedNow)
                {
                    desired = PunishingBirdDefOf.PunishingBird_Work;
                }
                else if (comp?.HoldingPlaformTargetComp?.CurrentlyContainedInRoom == true && Spawned && pather?.Moving == true)
                {
                    desired = PunishingBirdDefOf.PunishingBird_Fly;
                }
                else
                {
                    desired = PunishingBirdDefOf.PunishingBird_Idle;
                }
            }
            else if (IsPlayingMeleePose && !comp.IsPecking && !comp.IsPerformingMawAttack)
            {
                return;
            }
            else if (comp != null && comp.IsEnraged)
            {
                desired = comp.IsPerformingMawAttack
                    ? PunishingBirdDefOf.PunishingBird_EnragedAttack
                    : PunishingBirdDefOf.PunishingBird_EnragedFly;
            }
            else if (comp != null && comp.IsPecking)
            {
                desired = PunishingBirdDefOf.PunishingBird_Peck;
            }
            else
            {
                bool isMoving = Spawned && pather?.Moving == true;
                desired = isMoving
                    ? PunishingBirdDefOf.PunishingBird_Fly
                    : PunishingBirdDefOf.PunishingBird_FlyIdle;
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
            CompPunishingBird comp = BirdComp;
            if (comp != null)
            {
                if ((comp.IsPerformingMawAttack || comp.IsPecking) && pather?.Moving == true)
                {
                    pather.StopDead();
                }

                if ((comp.Escaped || comp.HoldingPlaformTargetComp?.CurrentlyContainedInRoom == true) && Spawned && !Dead)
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

        public bool TryGetDynamicFourColorResistance(FourColorDamageType damageType, out float resistance)
        {
            if (BirdComp?.IsEnraged == true)
            {
                resistance = 0.1f;
                return true;
            }

            resistance = 2.0f;
            return false;
        }

        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostApplyDamage(dinfo, totalDamageDealt);
            if (!Dead && totalDamageDealt > 0f && BirdComp?.Escaped == true)
            {
                BirdComp.TriggerEnrage(dinfo.Instigator as Pawn);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref facingWest, "pbFacingWest", false);
        }
    }
}
