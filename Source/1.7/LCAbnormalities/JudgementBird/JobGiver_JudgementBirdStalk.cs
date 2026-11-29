using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟突破 AI：缓慢踱步逼近最近人类目标，天平倾斜施法期间驻足等待。</summary>
    public class JobGiver_JudgementBirdStalk : ThinkNode_JobGiver
    {
        protected override Verse.AI.Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.Map == null)
            {
                return null;
            }

            CompJudgementBird comp = pawn.TryGetComp<CompJudgementBird>();
            if (comp == null || !comp.Escaped)
            {
                return null;
            }

            if (comp.IsJudging)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 30);
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position);
            if (target == null)
            {
                return null;
            }

            if (pawn.Position.DistanceTo(target.Position) <= 5.5f)
            {
                return JobMaker.MakeJob(JobDefOf.Wait, 35);
            }

            Verse.AI.Job stalk = JobMaker.MakeJob(JobDefOf.Goto, target);
            stalk.expiryInterval = 60;
            stalk.checkOverrideOnExpire = true;
            stalk.canBashDoors = true;
            return stalk;
        }
    }
}
