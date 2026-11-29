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
    /// <summary>
    /// O-02-62 审判鸟核心逻辑：首个蓝伤来源，完整驱动脑叶公司 Standing / Seeing / Walk / Judgement 四套 Spine 动画，
    /// 突破后周期性显化巨型不公天平与苍白审判领域，对 8.5 格内所有人类降下无视护甲的灵魂蓝伤，并以黑羽绞刑架处决陨落者。
    /// </summary>
    public class CompJudgementBird : CompLCAbnormality
    {
        // Exact BigChoo visibility window from Spine 긴새.json.txt (1.33s..4.73s -> ticks 80..284)
        private const int BigScaleStartTick = 80;
        private const int BigScaleEndTick = 284;
        private const int ScaleTiltChimeTick = 150;

        private bool isJudging;
        private int judgingElapsedTicks;
        private bool verdictExecuted;
        private int judgementCooldownTicks = 150;
        private int studyingGraceTicks;

        // Non-saved runtime reference to active cast domain & floating Unbalanced Scale sigil
        private Thing_JudgementCastAura activeCastAura;

        public CompProperties_JudgementBird PropsJudge => (CompProperties_JudgementBird)props;

        public bool IsJudging => isJudging;

        public bool IsBeingStudiedNow => studyingGraceTicks > 0 && !Escaped;

        public bool IsBigScaleVisible => isJudging && judgingElapsedTicks >= BigScaleStartTick && judgingElapsedTicks <= BigScaleEndTick;

        protected override void StudyEvent_Normal(Pawn studier)
        {
            base.StudyEvent_Normal(studier);
            if (Rand.Chance(0.50f))
            {
                QliphothCountCurrent--;
            }
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            QliphothCountCurrent--;
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            studyingGraceTicks = 120;
            (parent as LC_JudgementBirdPawn)?.UpdateAnimation();
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            studyingGraceTicks = 120;
            return base.Notify_StudyInterval(studier, workType);
        }

        public override void Notify_Studied(Pawn studier, bool interrupted = false)
        {
            base.Notify_Studied(studier, interrupted);
            studyingGraceTicks = 0;
            (parent as LC_JudgementBirdPawn)?.UpdateAnimation();
        }

        public override void Notify_Escaped()
        {
            base.Notify_Escaped();
            studyingGraceTicks = 0;
            CancelJudgementState();
            judgementCooldownTicks = 120;
            LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_On, parent);
            (parent as LC_JudgementBirdPawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            studyingGraceTicks = 0;
            CancelJudgementState();
            (parent as LC_JudgementBirdPawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            CancelJudgementState();
            base.Notify_Killed(prevMap, dinfo);
        }

        public override void TickContained()
        {
            base.TickContained();
            if (studyingGraceTicks > 0)
            {
                studyingGraceTicks--;
            }

            (parent as LC_JudgementBirdPawn)?.UpdateAnimation();
        }

        public override void TickBreached()
        {
            base.TickBreached();
            if (!Escaped || !(parent is Pawn pawn) || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
            {
                return;
            }

            if (isJudging)
            {
                judgingElapsedTicks++;

                // Recreate cast aura seamlessly if loaded from save mid-cast
                if (!verdictExecuted && (activeCastAura == null || activeCastAura.Destroyed) && judgingElapsedTicks < PropsJudge.judgementWindupTicks)
                {
                    activeCastAura = JudgementBirdVfxUtility.SpawnCastAura(pawn, PropsJudge.judgementRadius, Mathf.Max(30, PropsJudge.judgementWindupTicks - judgingElapsedTicks));
                }

                // Mid-cast brass scale tilt resonance right when BigChoo tilts heavily (t=2.5s)
                if (judgingElapsedTicks == ScaleTiltChimeTick)
                {
                    LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_On, pawn);
                }

                // Climax verdict moment right before BigChoo vanishes & arm snaps downward (t=4.58s)
                if (!verdictExecuted && judgingElapsedTicks >= PropsJudge.judgementWindupTicks)
                {
                    verdictExecuted = true;
                    if (activeCastAura != null && !activeCastAura.Destroyed)
                    {
                        activeCastAura.NotifyVerdictTriggered();
                        activeCastAura = null;
                    }

                    ExecuteSoulJudgement(pawn);
                }

                // End of full 330-tick Judgement animation (arm recovery complete)
                int totalAnim = Mathf.Max(PropsJudge.judgementWindupTicks + 30, PropsJudge.judgementTotalAnimTicks);
                if (judgingElapsedTicks >= totalAnim)
                {
                    isJudging = false;
                    judgingElapsedTicks = 0;
                    verdictExecuted = false;
                    judgementCooldownTicks = PropsJudge.judgementCooldownTicks;
                    (parent as LC_JudgementBirdPawn)?.UpdateAnimation(force: true);
                }

                return;
            }

            if (judgementCooldownTicks > 0)
            {
                judgementCooldownTicks--;
                return;
            }

            Pawn nearby = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position, PropsJudge.judgementRadius);
            if (nearby != null)
            {
                BeginJudgement(nearby);
            }
        }

        private void CancelJudgementState()
        {
            isJudging = false;
            judgingElapsedTicks = 0;
            verdictExecuted = false;
            if (activeCastAura != null && !activeCastAura.Destroyed)
            {
                activeCastAura.CancelEarly();
            }
            activeCastAura = null;
        }

        public void BeginJudgement(Pawn focusTarget = null)
        {
            if (parent == null || parent.Destroyed)
            {
                return;
            }

            isJudging = true;
            judgingElapsedTicks = 0;
            verdictExecuted = false;

            if (parent is LC_JudgementBirdPawn jbPawn)
            {
                if (focusTarget != null && focusTarget.Spawned)
                {
                    jbPawn.FaceToward(focusTarget.Position);
                }
                jbPawn.UpdateAnimation(force: true);
            }

            if (parent is Pawn casterPawn && casterPawn.Spawned)
            {
                if (activeCastAura != null && !activeCastAura.Destroyed)
                {
                    activeCastAura.CancelEarly();
                }
                activeCastAura = JudgementBirdVfxUtility.SpawnCastAura(casterPawn, PropsJudge.judgementRadius, PropsJudge.judgementWindupTicks);
            }

            LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_On, parent);
            Messages.Message(
                "LC_JudgementBird_ScaleTiltMsg".Translate(),
                parent,
                MessageTypeDefOf.ThreatBig,
                historical: false);
        }

        /// <summary>结算天平审判：释放全范围苍白灵魂冲击波，对范围内所有非森林三鸟单位造成蓝伤，并对陨落者降下黑羽绞刑架。</summary>
        public int ExecuteSoulJudgement(Pawn self)
        {
            if (self == null || !self.Spawned || self.Map == null)
            {
                return 0;
            }

            Map map = self.Map;
            IntVec3 center = self.Position;
            Vector3 centerVec = self.DrawPos.Yto0();
            float radiusSq = PropsJudge.judgementRadius * PropsJudge.judgementRadius;

            LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_Down, self);
            LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_Wave, self);
            JudgementBirdVfxUtility.SpawnPaleWave(map, centerVec, PropsJudge.judgementRadius);
            FleckMaker.ThrowDustPuffThick(centerVec, map, 3.0f, new Color(0.68f, 0.94f, 1.0f));

            for (int b = 0; b < 5; b++)
            {
                float ang = Rand.Range(0f, Mathf.PI * 2f);
                float spd = Rand.Range(0.025f, 0.055f);
                JudgementBirdVfxUtility.SpawnBandageWisp(
                    map,
                    centerVec + new Vector3(Rand.Range(-0.8f, 0.8f), 0f, Rand.Range(-0.2f, 1.1f)),
                    new Vector3(Mathf.Cos(ang) * spd, 0f, Mathf.Sin(ang) * spd + 0.015f),
                    Rand.Range(0.65f, 0.95f),
                    Rand.Range(45, 75));
            }

            int struck = 0;
            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn target = candidates[i];
                if (target == null || target == self || target.Dead || target.Destroyed || !target.Spawned)
                {
                    continue;
                }

                string dn = target.def?.defName;
                if (dn == "PunishingBird" || dn == "JudgementBird" || dn == "BigBird")
                {
                    continue;
                }

                if ((target.Position - center).LengthHorizontalSquared > radiusSq)
                {
                    continue;
                }

                Vector3 targetVec = target.DrawPos.Yto0();
                float palePoints = Rand.Range(PropsJudge.judgementPaleMin, PropsJudge.judgementPaleMax);

                // Crisp cross Pale verdict slash VFX on every judged victim
                float slashAngle = Rand.Range(0f, 360f);
                JudgementBirdVfxUtility.SpawnPaleSlash(map, targetVec, slashAngle, 1.85f, flipSweep: false, isGoldenVerdict: true, lifeTicks: 18);
                JudgementBirdVfxUtility.SpawnPaleSlash(map, targetVec, slashAngle + 105f, 1.65f, flipSweep: true, isGoldenVerdict: false, lifeTicks: 16);

                target.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_PaleDamage, palePoints, 1f, instigator: self));
                struck++;

                // Iconic Lobotomy Corporation Gallows execution VFX whenever a unit is killed by Judgement Bird (deduplicated with Patch_PawnKill)
                if (target.Dead || target.Destroyed)
                {
                    JudgementBirdVfxUtility.TrySpawnGallowsForVictim(target, map, targetVec);
                }
            }

            return struck;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref isJudging, "jbIsJudging", false);
            Scribe_Values.Look(ref judgingElapsedTicks, "jbJudgingElapsed", 0);
            Scribe_Values.Look(ref verdictExecuted, "jbVerdictExecuted", false);
            Scribe_Values.Look(ref judgementCooldownTicks, "jbJudgementCooldownTicks", 150);
            Scribe_Values.Look(ref studyingGraceTicks, "jbStudyingGraceTicks", 0);
        }
    }
}
