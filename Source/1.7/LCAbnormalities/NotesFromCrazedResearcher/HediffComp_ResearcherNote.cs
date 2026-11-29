using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Damage;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.NotesFromCrazedResearcher
{
    public class HediffComp_ResearcherNote :
        HediffComp,
        ILCPawnPostInterceptDamageHandler,
        ILCPawnStudyModifier,
        ILCPawnStudyCompleteListener
    {
        public Thing toolThing;
        private float cumulativeDamageTaken;
        private int completedStudies;
        private bool triggered;
        private bool warnedHighDanger;
        private bool notifiedSafeReady;

        public HediffCompProperties_ResearcherNote Props => (HediffCompProperties_ResearcherNote)props;

        public float CumulativeDamageTaken => cumulativeDamageTaken;

        public int CompletedStudies => completedStudies;

        public bool NotifiedSafeReady => notifiedSafeReady;

        public void MarkSafeReady()
        {
            notifiedSafeReady = true;
        }

        public override string CompTipStringExtra =>
            "LC_ResearcherNote_HediffTip".Translate(
                cumulativeDamageTaken.ToString("F0"),
                (Props?.maxCumulativeDamage ?? 60f).ToString("F0"),
                completedStudies,
                ((Props?.studySuccessRateBonus ?? 0.10f) * 100f).ToString("F0"));

        public bool TryHandleDamageAfterIntercept(Pawn pawn, ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = false;
            if (triggered || pawn != Pawn || pawn == null || pawn.Dead || dinfo.Amount <= 0f)
            {
                return false;
            }

            float delta = ComputeEffectiveTrackingDamage(pawn, dinfo);
            if (delta <= 0f)
            {
                return false;
            }

            cumulativeDamageTaken += delta;
            float limit = Props?.maxCumulativeDamage ?? 60f;
            if (cumulativeDamageTaken >= limit)
            {
                triggered = true;
                (toolThing as ThingWithComps)?.TryGetComp<CompNotesFromCrazedResearcher>()
                    ?.TriggerNoteExplosion(pawn, "LC_ResearcherNote_DamageExplodeMsg");
                absorbed = true;
                return true;
            }

            if (cumulativeDamageTaken >= limit * 0.5f && !warnedHighDanger)
            {
                warnedHighDanger = true;
                if (pawn.Spawned)
                {
                    ResearcherNoteDefOf.LC_ResearcherNote_PageTurn?.PlayOneShot(pawn);
                }

                Messages.Message(
                    "LC_ResearcherNote_DangerWarningMsg".Translate(
                        pawn.LabelShortCap,
                        cumulativeDamageTaken.ToString("F0"),
                        limit.ToString("F0")),
                    pawn,
                    MessageTypeDefOf.ThreatSmall,
                    historical: false);
            }

            return false;
        }

        private static float ComputeEffectiveTrackingDamage(Pawn pawn, DamageInfo dinfo)
        {
            FourColorDamageExtension ext = dinfo.Def?.GetModExtension<FourColorDamageExtension>();
            if (ext != null && ext.damageType != FourColorDamageType.None)
            {
                float adjusted = DamageUtils.ComputeAdjustedDamage(dinfo, pawn, ext.damageType, ext.riskLevel, out float effectiveResistance);
                if (effectiveResistance <= 0.001f || adjusted <= 0f)
                {
                    return 0f;
                }

                // 黑伤同时侵蚀生命与精神，按 HP+SP 双倍计入累计承伤
                if (ext.damageType == FourColorDamageType.Black && DamageUtils.CanTakeMentalDamage(pawn))
                {
                    return adjusted * 2f;
                }

                return adjusted;
            }

            return dinfo.Amount;
        }

        public float GetStudySuccessRateBonus(Pawn studier, CompAbnormality abnormality, EAnomalyWorkType workType)
        {
            if (studier == null || studier != Pawn || studier.Dead || triggered)
            {
                return 0f;
            }

            return Props?.studySuccessRateBonus ?? 0.10f;
        }

        public void OnStudyCompleted(Pawn studier, CompAbnormality abnormality, LC_StudyResult result)
        {
            if (studier != Pawn || abnormality == null || abnormality.parent == toolThing)
            {
                return;
            }

            if (abnormality.parent?.TryGetComp<CompAbnormalityTool>() != null)
            {
                return;
            }

            completedStudies++;
            (toolThing as ThingWithComps)?.TryGetComp<CompNotesFromCrazedResearcher>()?.NotifyStudyPulse(Pawn);
        }

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_References.Look(ref toolThing, "rnToolThing");
            Scribe_Values.Look(ref cumulativeDamageTaken, "rnCumulativeDamageTaken", 0f);
            Scribe_Values.Look(ref completedStudies, "rnCompletedStudies", 0);
            Scribe_Values.Look(ref triggered, "rnTriggered", false);
            Scribe_Values.Look(ref warnedHighDanger, "rnWarnedHighDanger", false);
            Scribe_Values.Look(ref notifiedSafeReady, "rnNotifiedSafeReady", false);
        }
    }
}
