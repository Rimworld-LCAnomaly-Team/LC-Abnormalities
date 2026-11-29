using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>幸灾乐祸突破 AI：视野外完全静止等待，视野内且非技能硬直期间高速追杀最近人类。</summary>
    public class JobGiver_SchadenfreudeHunt : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Map == null)
            {
                return null;
            }

            CompSchadenfreude comp = pawn.TryGetComp<CompSchadenfreude>();
            if (comp == null || !comp.IsWatchedActive || comp.IsActionLocked)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position, 60f, p => p != pawn);
            if (target == null)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 30);
            }

            if (pawn.Position.DistanceTo(target.Position) <= 1.8f)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Job chase = JobMaker.MakeJob(JobDefOf.Goto, target);
            chase.expiryInterval = 45;
            chase.checkOverrideOnExpire = true;
            chase.canBashDoors = true;
            return chase;
        }
    }
}
