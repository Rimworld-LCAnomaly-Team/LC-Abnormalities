using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    public class JobGiver_ButterflyCombat : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompFuneralOfDeadButterflies comp = pawn.TryGetComp<CompFuneralOfDeadButterflies>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsCoffinOpen || comp.IsPlayingAttackAnim)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
            if (target == null)
            {
                return null;
            }

            float dist = pawn.Position.DistanceTo(target.Position);
            if (dist <= 9f)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 45);
            }

            Verse.AI.Job approach = JobMaker.MakeJob(JobDefOf.Goto, target);
            approach.expiryInterval = 60;
            approach.checkOverrideOnExpire = true;
            approach.canBashDoors = true;
            return approach;
        }
    }
}
