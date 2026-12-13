using System.Collections.Generic;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Shared
{
    /// <summary>通用脑叶异想体核心组件基类，统一处理四维工作概率、工作伤害、逃脱信封与死亡化蛋。</summary>
    public class CompLCAbnormality : CompAbnormality
    {
        public new CompProperties_LCAbnormality Props => (CompProperties_LCAbnormality)props;

        // 保持原有攻击占用时间，把整段关键帧映射到该窗口。切到技能或处决时不改动新动画的时钟。
        protected void TickMeleeAnimation(ref int ticksLeft, int window, AnimationDef clip)
        {
            ticksLeft--;
            if (ticksLeft <= 0 || window <= 1 || clip == null) return;
            PawnRenderTree tree = (parent as Pawn)?.Drawer?.renderer?.renderTree;
            if (tree?.currentAnimation != clip || clip.durationTicks <= 1 || clip.durationTicks == window) return;
            int elapsed = Mathf.Clamp(window - ticksLeft, 0, window - 1);
            int frame = Mathf.RoundToInt((clip.durationTicks - 1f) * elapsed / (window - 1));
            tree.animationStartTick = GenTicks.TicksGame - frame;
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            escaped = false;
            if (parent != null)
            {
                AbnormalityUtility.Discover(parent.def);
            }
        }

        public override void Notify_Escaped()
        {
            if (!Props.allowRoamingOutsideContainment)
            {
                parent?.Kill();
                return;
            }

            bool wasEscaped = escaped;
            base.Notify_Escaped();
            if (!wasEscaped && !Props.escapedLetterLabelKey.NullOrEmpty() && !Props.escapedLetterTextKey.NullOrEmpty())
            {
                Find.LetterStack.ReceiveLetter(
                    Props.escapedLetterLabelKey.Translate(),
                    Props.escapedLetterTextKey.Translate(parent.LabelCap),
                    LetterDefOf.ThreatBig,
                    parent);
            }
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(prevMap, dinfo);
            SpawnDyingFx(prevMap);
        }

        protected virtual void SpawnDyingFx(Map prevMap)
        {
            Map targetMap = prevMap ?? parent?.MapHeld;
            IntVec3 targetPos = parent?.PositionHeld ?? IntVec3.Invalid;
            if (suppressEggOnDeath)
            {
                if (targetMap != null && targetPos.InBounds(targetMap))
                {
                    AbnormalityUtility.Burst(targetPos, targetMap, 1.4f);
                }
                return;
            }

            if (Props.dyingFxDef == null || targetMap == null || !targetPos.InBounds(targetMap))
            {
                return;
            }

            if (!Props.killedLetterLabelKey.NullOrEmpty() && !Props.killedLetterTextKey.NullOrEmpty() && Escaped)
            {
                Find.LetterStack.ReceiveLetter(
                    Props.killedLetterLabelKey.Translate(),
                    Props.killedLetterTextKey.Translate(parent.LabelCap),
                    LetterDefOf.PositiveEvent,
                    new LookTargets(targetPos, targetMap));
            }

            if (GenSpawn.Spawn(Props.dyingFxDef, targetPos, targetMap) is LC_FX_Standard fx)
            {
                fx.InitWith((Pawn)parent);
            }
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            bool success = base.Notify_StudyInterval(studier, workType);
            if (!success && Props.workDamageDef != null && studier?.parent is Pawn worker && !worker.Dead && worker.Spawned)
            {
                float dmg = Props.workDamageRange.RandomInRange;
                if (dmg > 0f)
                {
                    worker.TakeDamage(new DamageInfo(Props.workDamageDef, dmg, instigator: parent));
                }
            }

            return success;
        }

        /// <summary>供收容平台内的 Tick 调用。</summary>
        public virtual void TickContained()
        {
        }

        /// <summary>供出逃期间的 Tick 调用。</summary>
        public virtual void TickBreached()
        {
        }

        protected override float StudySuccessRateCalculate(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            float baseRate = base.StudySuccessRateCalculate(studier, workType);
            float typeRate = LookupProb(studier, workType);
            if (typeRate <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp(baseRate + typeRate, 0f, 0.95f);
        }

        private float LookupProb(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            List<float> table = null;
            EPawnStatus stat = EPawnStatus.Fortitude;
            switch (workType)
            {
                case EAnomalyWorkType.Instinct:
                    table = Props.instinctProbs;
                    stat = EPawnStatus.Fortitude;
                    break;
                case EAnomalyWorkType.Insight:
                    table = Props.insightProbs;
                    stat = EPawnStatus.Prudence;
                    break;
                case EAnomalyWorkType.Attachment:
                    table = Props.attachmentProbs;
                    stat = EPawnStatus.Temperance;
                    break;
                case EAnomalyWorkType.Repression:
                    table = Props.repressionProbs;
                    stat = EPawnStatus.Justice;
                    break;
                default:
                    return 0f;
            }

            if (table == null || table.Count == 0)
            {
                return 0.5f;
            }

            int levelIdx = studier != null
                ? Mathf.Clamp((int)studier.GetPawnStatusELevel(stat) - 1, 0, table.Count - 1)
                : 0;
            return table[levelIdx];
        }
    }
}
