using LCAnomalyCore.Comp;
using RimWorld;
using Verse;
using Verse.AI;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    public class JobGiver_ButterflyCombat : ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed)
                return null;

            var comp = pawn.GetComp<CompFuneralOfDeadButterflies>();
            if (comp?.Escaped != true)
                return null;
            if (comp.IsCoffinOpen || comp.IsPlayingAttackAnim)
                return JobMaker.MakeJob(JobDefOf.Wait, 10);

            Pawn target = comp.FindTarget(movement: true);
            if (target == null)
                return null;

            // 隔墙的近邻也需要寻路。只有已取得射界时才沿目标周围换位。
            IntVec3 destination = target.Position;
            if (pawn.Position.InHorDistOf(target.Position, 9f)
                && GenSight.LineOfSight(pawn.Position, target.Position, pawn.Map))
            {
                if (!CellFinder.TryFindRandomCellNear(pawn.Position, pawn.Map, 4,
                    c => !c.InHorDistOf(pawn.Position, 1.5f) && c.InHorDistOf(target.Position, 9f)
                        && !c.InHorDistOf(target.Position, 3f) && c.Standable(pawn.Map)
                        && c.GetFirstPawn(pawn.Map) == null && GenSight.LineOfSight(c, target.Position, pawn.Map)
                        && GenSight.LineOfSight(pawn.Position, c, pawn.Map)
                        && pawn.CanReach(c, PathEndMode.OnCell, Danger.Deadly), out destination))
                    return JobMaker.MakeJob(JobDefOf.Wait, 30);
            }

            var approach = JobMaker.MakeJob(JobDefOf.Goto, destination);
            approach.expiryInterval = 60;
            approach.checkOverrideOnExpire = true;
            approach.canBashDoors = true;
            return approach;
        }
    }
}
