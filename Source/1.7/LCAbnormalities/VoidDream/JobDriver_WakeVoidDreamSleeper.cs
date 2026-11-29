using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.VoidDream
{
    /// <summary>唤醒陷入虚空催眠的同伴并驱散其噩梦。</summary>
    public class JobDriver_WakeVoidDreamSleeper : JobDriver
    {
        private Pawn TargetSleeper => (Pawn)job.targetA.Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetSleeper, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.Wait(60).WithProgressBarToilDelay(TargetIndex.A);
            Toil wake = ToilMaker.MakeToil("WakeVoidDreamSleeper");
            wake.initAction = delegate
            {
                Pawn target = TargetSleeper;
                if (target != null && !target.Dead)
                {
                    Hediff sleep = target.health?.hediffSet?.GetFirstHediffOfDef(VoidDreamDefOf.LC_VoidDreamSleep);
                    if (sleep != null)
                    {
                        target.health.RemoveHediff(sleep);
                    }
                    if (target.Map != null)
                    {
                        FleckMaker.ThrowDustPuffThick(target.DrawPos, target.Map, 1.1f, new Color(0.92f, 0.90f, 1.0f));
                    }
                    Messages.Message("LC_VoidDream_WokeMsg".Translate(target.LabelShortCap, pawn.LabelShortCap), target, MessageTypeDefOf.PositiveEvent, historical: false);
                }
            };
            wake.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return wake;
        }
    }
}
