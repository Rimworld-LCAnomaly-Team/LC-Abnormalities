using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.AllAroundHelper
{
    public class LC_AllAroundHelperPawn : LC_StandardEntityPawn, ILCMeleeAnimation
    {
        public CompAllAroundHelper HelperComp => EntityComp as CompAllAroundHelper;

        internal bool IsMeleeSpinning => IsPlayingMeleePose;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override string CurrentBodyTexPath =>
            HelperComp?.IsSawingActive == true
                ? "Things/Pawn/AllAroundHelper/AllAroundHelper_Sawing"
                : "Things/Pawn/AllAroundHelper/AllAroundHelper";

        public override Vector2 CurrentBodyDrawSize => new Vector2(2.55f, 2.55f);

        public void PlayChargeAnimation()
        {
            if (AllAroundHelperDefOf.AllAroundHelper_Charge != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(AllAroundHelperDefOf.AllAroundHelper_Charge);
            }
        }

        public void PlaySpinAnimation()
        {
            if (AllAroundHelperDefOf.AllAroundHelper_Spin != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(AllAroundHelperDefOf.AllAroundHelper_Spin);
            }
        }

        public void PlayShutdownAnimation()
        {
            if (AllAroundHelperDefOf.AllAroundHelper_Shutdown != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(AllAroundHelperDefOf.AllAroundHelper_Shutdown);
            }
        }

        public bool TryPlayMeleeAnimation(Thing target)
        {
            if (IsHeldOnPlatform || LCComp?.Escaped != true) return false;
            if (HelperComp.IsSawingActive || HelperComp.IsShuttingDown) return true;
            return TryPlayMeleePose(AllAroundHelperDefOf.AllAroundHelper_Spin);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompAllAroundHelper comp = HelperComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                if (comp != null && comp.IsBeingStudiedNow)
                {
                    desired = AllAroundHelperDefOf.AllAroundHelper_Work;
                }
                else if (comp != null && comp.QliphothCountCurrent <= 1)
                {
                    desired = AllAroundHelperDefOf.AllAroundHelper_Lv2_Idle;
                }
                else
                {
                    desired = AllAroundHelperDefOf.AllAroundHelper_Lv1_Idle;
                }
            }
            else if (comp != null && comp.IsDashing)
            {
                desired = AllAroundHelperDefOf.AllAroundHelper_Spin;
            }
            else if (comp != null && comp.IsCharging)
            {
                desired = AllAroundHelperDefOf.AllAroundHelper_Charge;
            }
            else if (comp != null && comp.IsShuttingDown)
            {
                desired = AllAroundHelperDefOf.AllAroundHelper_Shutdown;
            }
            else if (IsPlayingMeleePose)
            {
                return;
            }
            else
            {
                desired = AllAroundHelperDefOf.AllAroundHelper_Breached_Move;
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
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompAllAroundHelper comp = HelperComp;
            if (comp != null && (comp.IsCharging || comp.IsDashing || comp.IsShuttingDown) && pather?.Moving == true)
            {
                pather.StopDead();
            }

            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }
    }
}
