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
    /// <summary>惩戒鸟突破后的行为节点：暴怒时全速追逐目标并在贴身处发动巨口处决；温和时随机轻啄四周。</summary>
    public class JobGiver_PunishingBirdPeck : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompPunishingBird comp = (pawn as LC_PunishingBirdPawn)?.BirdComp ?? pawn.TryGetComp<CompPunishingBird>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsPerformingMawAttack || comp.IsPecking)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 15);
            }

            if (comp.IsEnraged)
            {
                Pawn rageTarget = comp.RageTarget;
                if (rageTarget == null || rageTarget.Dead || !rageTarget.Spawned || rageTarget.Map != pawn.Map)
                {
                    rageTarget = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
                }

                if (rageTarget == null)
                {
                    return null;
                }

                if (pawn.Position.DistanceTo(rageTarget.Position) <= 1.9f)
                {
                    return JobMaker.MakeJob(JobDefOf.Wait, 15);
                }

                Verse.AI.Job chase = JobMaker.MakeJob(JobDefOf.Goto, rageTarget);
                chase.expiryInterval = 30;
                chase.checkOverrideOnExpire = true;
                chase.canBashDoors = true;
                return chase;
            }

            Pawn calmTarget = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position, 18f);
            if (calmTarget == null)
            {
                return null;
            }

            if (pawn.Position.DistanceTo(calmTarget.Position) <= 1.6f)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 45);
            }

            Verse.AI.Job hop = JobMaker.MakeJob(JobDefOf.Goto, calmTarget);
            hop.expiryInterval = 90;
            hop.checkOverrideOnExpire = true;
            return hop;
        }
    }
}
