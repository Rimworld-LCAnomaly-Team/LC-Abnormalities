using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.WellCheers
{
    /// <summary>殖民者直接走近收容平台从韦尔奇乐牌汽水机接汽水饮用的工作驱动。</summary>
    public class JobDriver_DrinkWellCheers : JobDriver
    {
        private Thing TargetDrinkThing => job.targetA.Thing;

        private CompWellCheers WellCheersComp =>
            (TargetDrinkThing as IAbnormalityContainmentUnit)?.HeldPawn?.TryGetComp<CompWellCheers>()
            ?? TargetDrinkThing?.TryGetComp<CompWellCheers>();

        private WellCheersFlavor SelectedFlavor =>
            job.count == (int)WellCheersFlavor.Red
                ? WellCheersFlavor.Red
                : (job.count == (int)WellCheersFlavor.Blue ? WellCheersFlavor.Blue : WellCheersFlavor.Purple);

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(TargetDrinkThing, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOn(() => WellCheersComp == null || !WellCheersComp.CanDirectDrink(pawn).Accepted);

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);

            int duration = Mathf.Max(30, WellCheersComp?.PropsWellCheers?.directDrinkDurationTicks ?? 150);
            Toil drinkWait = Toils_General.WaitWith(TargetIndex.A, duration, useProgressBar: true, maintainPosture: false, maintainSleep: false, TargetIndex.A);
            drinkWait.initAction = delegate
            {
                WellCheersComp?.Notify_DirectDrinkStart(pawn, SelectedFlavor);
            };
            drinkWait.AddPreTickAction(delegate
            {
                WellCheersComp?.Notify_DirectDrinkTick(pawn);
            });
            drinkWait.PlaySustainerOrSound(() => WellCheersDefOf.LC_WellCheers_WorkLoop);
            yield return drinkWait;

            Toil finish = ToilMaker.MakeToil("CompleteDrinkWellCheers");
            finish.initAction = delegate
            {
                WellCheersComp?.CompleteDirectDrink(pawn, SelectedFlavor);
            };
            finish.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return finish;
        }
    }
}
