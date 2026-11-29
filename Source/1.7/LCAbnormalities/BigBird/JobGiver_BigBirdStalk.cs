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
    public class JobGiver_BigBirdStalk : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompBigBird comp = pawn.TryGetComp<CompBigBird>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsPerformingDeadshot || comp.IsPerformingAttract)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
            if (target == null)
            {
                return null;
            }

            if (pawn.Position.DistanceTo(target.Position) <= comp.PropsBigBird.biteRange)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 30);
            }

            Verse.AI.Job stalk = JobMaker.MakeJob(JobDefOf.Goto, target);
            stalk.expiryInterval = 90;
            stalk.checkOverrideOnExpire = true;
            stalk.canBashDoors = true;
            return stalk;
        }
    }
}
