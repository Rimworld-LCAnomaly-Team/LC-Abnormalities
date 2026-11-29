using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手出逃 AI：蓄力/冲锋/过热宕机期间停止移动交由 TickBreached 推进，常态迅速逼近最近人类目标。</summary>
    public class JobGiver_AllAroundHelperHunt : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompAllAroundHelper comp = pawn.TryGetComp<CompAllAroundHelper>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsSawingActive || comp.IsShuttingDown)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
            if (target == null)
            {
                return null;
            }

            if (pawn.Position == target.Position || pawn.Position.AdjacentTo8Way(target.Position))
            {
                Verse.AI.Job wait = JobMaker.MakeJob(JobDefOf.Wait, 15);
                wait.expiryInterval = 15;
                return wait;
            }

            if (!pawn.CanReach(target, Verse.AI.PathEndMode.OnCell, Verse.Danger.Deadly, canBashDoors: true))
            {
                Verse.AI.Job wait = JobMaker.MakeJob(JobDefOf.Wait, 30);
                wait.expiryInterval = 30;
                return wait;
            }

            Verse.AI.Job approach = JobMaker.MakeJob(JobDefOf.Goto, target);
            approach.expiryInterval = 45;
            approach.checkOverrideOnExpire = true;
            approach.canBashDoors = true;
            approach.locomotionUrgency = LocomotionUrgency.Sprint;
            return approach;
        }
    }
}
