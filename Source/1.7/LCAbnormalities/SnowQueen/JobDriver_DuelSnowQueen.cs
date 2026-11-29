using System.Collections.Generic;
using System.Linq;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    public class JobDriver_DuelSnowQueen : JobDriver
    {
        private bool duelStarted;
        private bool duelResolved;
        private int duelElapsedTicks;
        private float clashWhiteDamage = 4f;

        private Thing TargetDuelThing => job.targetA.Thing;

        private CompSnowQueen SnowComp =>
            (TargetDuelThing as IAbnormalityContainmentUnit)?.HeldPawn?.TryGetComp<CompSnowQueen>()
            ?? TargetDuelThing?.TryGetComp<CompSnowQueen>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetDuelThing, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => SnowComp == null || !SnowComp.HasFrozenCaptive);

            AddFinishAction(_ =>
            {
                CompSnowQueen comp = SnowComp;
                comp?.ClearActiveDuelist(pawn);
                if (duelStarted
                    && !duelResolved
                    && comp != null
                    && comp.HasFrozenCaptive
                    && (pawn.Dead || pawn.Downed || pawn.InMentalState))
                {
                    duelResolved = true;
                    comp.ResolveDuelDefeat(pawn);
                }
            });

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            int duration = Mathf.Max(60, SnowComp?.PropsSnow?.duelDurationTicks ?? 240);
            Toil duelWait = Toils_General.Wait(duration).WithProgressBarToilDelay(TargetIndex.A);
            duelWait.initAction = delegate
            {
                CompSnowQueen comp = SnowComp;
                if (comp == null)
                {
                    return;
                }

                duelStarted = true;
                duelElapsedTicks = 0;
                clashWhiteDamage = comp.PropsSnow.duelWhiteDamageTotalRange.RandomInRange / 3f;
                comp.SetActiveDuelist(pawn);
                comp.BeginDuelAnimation();
                LCAbnormalitiesHelper.PlaySoundAt(SnowQueenDefOf.LC_SnowQueen_Fight, TargetDuelThing);
            };
            duelWait.AddPreTickAction(delegate
            {
                if (duelResolved)
                {
                    return;
                }

                duelElapsedTicks++;
                pawn.rotationTracker?.FaceTarget(TargetDuelThing);

                CompSnowQueen comp = SnowComp;
                if (comp == null || !comp.HasFrozenCaptive)
                {
                    return;
                }

                if (duelElapsedTicks == 60 || duelElapsedTicks == 120 || duelElapsedTicks == 180)
                {
                    pawn.TakeDamage(new DamageInfo(
                        LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage,
                        clashWhiteDamage,
                        0.4f,
                        instigator: comp.parent));
                    LCAbnormalitiesHelper.PlaySoundAt(SnowQueenDefOf.LC_SnowQueen_Fight, TargetDuelThing);
                    if (TargetDuelThing != null && TargetDuelThing.Map != null)
                    {
                        SnowQueenVfxUtility.SpawnFrostSplinterHit(TargetDuelThing.Map, TargetDuelThing.DrawPos);
                    }
                }

                if (pawn.Dead || pawn.Downed || pawn.InMentalState)
                {
                    duelResolved = true;
                    comp.ResolveDuelDefeat(pawn);
                    EndJobWith(JobCondition.Incompletable);
                }
            });
            yield return duelWait;

            Toil finish = ToilMaker.MakeToil("ResolveSnowQueenDuel");
            finish.initAction = delegate
            {
                duelResolved = true;
                SnowComp?.ResolveDuel(pawn);
            };
            finish.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return finish;
        }
    }
}
