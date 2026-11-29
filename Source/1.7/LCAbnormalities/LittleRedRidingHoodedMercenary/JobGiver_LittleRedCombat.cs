using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>小红帽雇佣兵战斗 AI：仅负责追击移动或攻击驻足，不在此处销毁实体。</summary>
    public class JobGiver_LittleRedCombat : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Map == null)
            {
                return null;
            }

            CompLittleRedRidingHoodedMercenary comp = pawn.TryGetComp<CompLittleRedRidingHoodedMercenary>();
            if (comp == null)
            {
                return null;
            }

            // Hold stance cleanly during heavy committed swing/throw/gun animations
            if (comp.IsBusyInAttackAnimation)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = comp.FindCombatTarget();
            if (target == null)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 45);
            }

            if (pawn.Position.DistanceTo(target.Position) <= 1.9f)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 25);
            }

            Job chase = JobMaker.MakeJob(JobDefOf.Goto, target);
            chase.expiryInterval = 60;
            chase.checkOverrideOnExpire = true;
            chase.canBashDoors = !comp.IsHired;
            return chase;
        }
    }
}
