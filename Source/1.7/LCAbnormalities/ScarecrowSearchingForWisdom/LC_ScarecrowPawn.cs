using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public class LC_ScarecrowPawn : LC_StandardEntityPawn
    {
        public CompScarecrowSearchingForWisdom ScarecrowComp => EntityComp as CompScarecrowSearchingForWisdom;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null) return;
            CompScarecrowSearchingForWisdom comp = ScarecrowComp;
            AnimationDef desired;
            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = ScarecrowDefOf.Scarecrow_Contained_Idle;
            }
            else if (comp != null && comp.IsDrainingBrain)
            {
                desired = ScarecrowDefOf.Scarecrow_Drink;
            }
            else if (comp != null && comp.IsAttacking)
            {
                desired = comp.UseAttack2Anim ? ScarecrowDefOf.Scarecrow_Attack2 : ScarecrowDefOf.Scarecrow_Attack1;
            }
            else if (pather != null && pather.Moving)
            {
                desired = ScarecrowDefOf.Scarecrow_Walk;
            }
            else
            {
                desired = ScarecrowDefOf.Scarecrow_Breached_Idle;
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
            CompScarecrowSearchingForWisdom comp = ScarecrowComp;
            if (comp != null && comp.IsDrainingBrain && pather?.Moving == true)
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
