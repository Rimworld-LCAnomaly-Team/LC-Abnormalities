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
    /// <summary>大鸟提灯魅惑状态：持续引导宿主走向大鸟、维持头顶黄→橙→红眼眸标记，并提供手动打破恍惚的微操按钮（消耗少量白伤挣脱）。</summary>
    public class HediffComp_BigBirdEnchanted : HediffComp
    {
        public Pawn bigBird;
        private Thing_BigBirdEyeMark activeMark;

        public void EnsureEyeMark()
        {
            if (Pawn == null || !Pawn.Spawned || Pawn.Map == null || Pawn.Dead)
            {
                return;
            }

            if (activeMark == null || activeMark.Destroyed || activeMark.Map != Pawn.Map)
            {
                activeMark = BigBirdVfxUtility.SpawnEnchantEyeMark(Pawn, bigBird);
            }
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            if (bigBird == null || bigBird.Dead || bigBird.Destroyed || !bigBird.Spawned || bigBird.Map != Pawn.Map)
            {
                severityAdjustment = -1f;
                return;
            }

            EnsureEyeMark();

            if (Pawn.IsHashIntervalTick(60) && !Pawn.Downed && !Pawn.Dead && BigBirdDefOf.LC_BigBirdApproach != null
                && Pawn.CurJobDef != BigBirdDefOf.LC_BigBirdApproach)
            {
                Pawn.jobs?.StartJob(JobMaker.MakeJob(BigBirdDefOf.LC_BigBirdApproach, bigBird), JobCondition.InterruptForced);
            }
        }

        public override void CompPostPostRemoved()
        {
            base.CompPostPostRemoved();
            if (activeMark != null && !activeMark.Destroyed)
            {
                activeMark.Destroy();
            }
            activeMark = null;
        }

        public override IEnumerable<Gizmo> CompGetGizmos()
        {
            if (Pawn != null && Pawn.IsColonistPlayerControlled)
            {
                yield return new Command_Action
                {
                    defaultLabel = "LC_BigBird_SnapOutGizmoLabel".Translate(),
                    defaultDesc = "LC_BigBird_SnapOutGizmoDesc".Translate(),
                    icon = TexCommand.Draft,
                    action = delegate
                    {
                        Pawn.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, 10f));
                        Pawn.health?.RemoveHediff(parent);
                        Pawn.jobs?.EndCurrentJob(JobCondition.InterruptForced);
                    }
                };
            }
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_References.Look(ref bigBird, "bbEnchantSource");
        }
    }
}
