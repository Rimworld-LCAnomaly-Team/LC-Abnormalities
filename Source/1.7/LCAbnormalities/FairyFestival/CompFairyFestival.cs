using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// F-04-83 精灵盛宴核心逻辑：
    /// 驱动多部件振翅悬停、工作迎候、祝福派遣（Give_fairy）与嫉妒分食（Feast）动画及定制 GLSL 演出特效；
    /// 研究后赋予受试者温和疗愈与护卫小精灵随行标记，一旦受试者去照料其他异想体即刻触发猩红分食处决。
    /// </summary>
    public class CompFairyFestival : CompLCAbnormality
    {
        public CompProperties_FairyFestival PropsFairy => (CompProperties_FairyFestival)props;

        public LC_FairyFestivalPawn FairyPawn => parent as LC_FairyFestivalPawn;

        public override void Notify_StudyStart(Pawn studier)
        {
            base.Notify_StudyStart(studier);
            FairyPawn?.NotifyWorkingTick();
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            FairyPawn?.NotifyWorkingTick();
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            FairyPawn?.NotifyWorkingTick();
            return base.Notify_StudyInterval(studier, workType);
        }

        protected override void StudyEvent_Good(Pawn studier)
        {
            base.StudyEvent_Good(studier);
            ApplyCare(studier, PropsFairy.goodHealAmount, PropsFairy.goodMentalRestore, showGoodMessage: true);
        }

        protected override void StudyEvent_Normal(Pawn studier)
        {
            base.StudyEvent_Normal(studier);
            ApplyCare(studier, PropsFairy.normalHealAmount, PropsFairy.normalMentalRestore, showGoodMessage: false);
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            if (studier != null && !studier.Dead && PropsFairy.badNibbleRedDamage > 0f)
            {
                if (studier.MapHeld != null && studier.PositionHeld.InBounds(studier.MapHeld))
                {
                    Vector3 victimPos = studier.Spawned ? studier.DrawPos.Yto0() : studier.PositionHeld.ToVector3Shifted().Yto0();
                    Vector3 sourcePos = parent != null && parent.Spawned ? parent.DrawPos.Yto0() : (parent?.PositionHeld.ToVector3Shifted().Yto0() ?? victimPos + Vector3.left);
                    Vector3 dir = (victimPos - sourcePos).Yto0();
                    float yaw = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg : 0f;
                    FairyFestivalVfxUtility.SpawnWingbeatSlash(studier.MapHeld, victimPos, yaw, scale: 1.55f, flipSweep: Rand.Bool, crimsonFeastMode: true, durationTicks: 16);
                }

                studier.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, PropsFairy.badNibbleRedDamage, instigator: parent));
            }
            ApplyCare(studier, 0f, 0f, showGoodMessage: false);
        }

        private void ApplyCare(Pawn studier, float healAmount, float mentalRestore, bool showGoodMessage)
        {
            if (studier == null || studier.Dead)
            {
                return;
            }

            if (healAmount > 0f)
            {
                LCAbnormalitiesHelper.HealInjuries(studier, healAmount);
            }

            if (mentalRestore > 0f)
            {
                LCAbnormalitiesHelper.RestoreMentalHealth(studier, mentalRestore, 0.08f);
            }

            HediffDef careDef = PropsFairy.careHediffDef ?? FairyFestivalDefOf.LC_FairyCare;
            LCAbnormalitiesHelper.ApplyOrRefreshHediff(studier, careDef, 1f);
            LCAbnormalitiesHelper.PlaySoundAt(FairyFestivalDefOf.LC_FairyFestival_Special, parent);

            // Trigger authentic Spine Give_fairy animation + dispatch glowing guardian fairies to the studier
            FairyPawn?.PlayGiveFairyAnimation();

            Map map = studier.MapHeld ?? parent?.MapHeld;
            if (map != null)
            {
                Vector3 fromPos = parent != null && parent.Spawned
                    ? parent.DrawPos.Yto0()
                    : (parent?.PositionHeld.ToVector3Shifted().Yto0() ?? studier.PositionHeld.ToVector3Shifted().Yto0());
                Vector3 toPos = studier.Spawned
                    ? studier.DrawPos.Yto0()
                    : studier.PositionHeld.ToVector3Shifted().Yto0();
                FairyFestivalVfxUtility.SpawnBlessingDispatch(map, fromPos, toPos);
            }

            Hediff careHediff = studier.health?.hediffSet?.GetFirstHediffOfDef(careDef);
            careHediff?.TryGetComp<HediffComp_FairyCare>()?.EnsureSwarmActive();

            if (showGoodMessage)
            {
                Messages.Message(
                    "LC_FairyFestival_CareMsg".Translate(studier.LabelShortCap),
                    studier,
                    MessageTypeDefOf.PositiveEvent,
                    historical: false);
            }
        }
    }
}
