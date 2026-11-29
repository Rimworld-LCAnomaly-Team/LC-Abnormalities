using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public class JobGiver_WarmHeartedWoodsmanHunt : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Map == null) return null;
            CompWarmHeartedWoodsman comp = pawn.TryGetComp<CompWarmHeartedWoodsman>();
            if (comp != null && comp.ShouldSeekCorpseToEat(out Corpse corpse))
            {
                if (pawn.Position.AdjacentTo8WayOrInside(corpse.Position))
                {
                    comp.ConsumeCorpseHeart(corpse);
                    return JobMaker.MakeJob(JobDefOf.Wait, 40);
                }
                Job go = JobMaker.MakeJob(JobDefOf.Goto, corpse);
                go.expiryInterval = 50;
                go.checkOverrideOnExpire = true;
                go.canBashDoors = true;
                return go;
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position, 65f, p => p != pawn);
            if (target == null) return null;

            Job attack = JobMaker.MakeJob(JobDefOf.AttackMelee, target);
            attack.expiryInterval = 60;
            attack.checkOverrideOnExpire = true;
            attack.canBashDoors = true;
            return attack;
        }
    }
}
