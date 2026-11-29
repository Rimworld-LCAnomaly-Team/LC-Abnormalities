using LCAbnormalities.Shared;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    public class JobGiver_ScorchedGirlCharge : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompScorchedGirl comp = pawn.TryGetComp<CompScorchedGirl>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsPrimingDetonation)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 20);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
            if (target == null)
            {
                return null;
            }

            if (pawn.Position.DistanceTo(target.Position) <= comp.PropsScorched.detonateDistance)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 15);
            }

            Verse.AI.Job charge = JobMaker.MakeJob(JobDefOf.Goto, target);
            charge.expiryInterval = 30;
            charge.checkOverrideOnExpire = true;
            charge.canBashDoors = true;
            charge.locomotionUrgency = LocomotionUrgency.Sprint;
            return charge;
        }
    }
}
