using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.ModExtensions;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    /// <summary>
    /// O-03-60 宇宙碎片核心逻辑：
    /// 1. 作业结果为“一般”时有 50% 概率降低 1 点逆卡巴拉计数器（上限 2）；
    /// 2. 作业结果为“差”时有 70% 概率降低计数器（优不恢复）；
    /// 3. 作业期间若员工陷入恐慌 / 精神濒危（≥98% 精神伤害或 InMentalState），立即触发计数器 -1；
    /// 4. 计数器归 0 出逃后蜕变为无面巨口异怪形态，近战造成黑伤（11~15）并周期性高歌发射彩色音波造成范围白伤；
    /// 5. 专属 E.G.O. 长枪在谨慎 < V 级员工手中命中时有 10% 概率赋予“宇宙悟性”精神护盾。
    /// </summary>
    public class CompFragmentOfTheUniverse : CompLCAbnormality, ILCMeleeAnimation
    {
        private Pawn activeStudier;
        private bool panicDroppedThisStudy;
        private bool suppressMeltdown;
        private int transformTicksLeft;
        private int attackTicksLeft;
        private int singStartTicksLeft;
        private int singTicksLeft;
        private int singCooldown;
        private int nextSingPulseTick;

        public CompProperties_FragmentOfTheUniverse PropsCosmos => (CompProperties_FragmentOfTheUniverse)props;

        public bool IsTransforming => Escaped && transformTicksLeft > 0;
        public bool IsBreachedVisual => Escaped && transformTicksLeft <= 0;
        public bool IsAttacking => Escaped && attackTicksLeft > 0;
        public bool IsSingStarting => Escaped && singStartTicksLeft > 0;
        public bool IsSinging => Escaped && singTicksLeft > 0;
        public bool IsSingLocked => IsTransforming || IsSingStarting || IsSinging;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref activeStudier, "cosmosActiveStudier");
            Scribe_Values.Look(ref panicDroppedThisStudy, "cosmosPanicDropped", false);
            Scribe_Values.Look(ref transformTicksLeft, "cosmosTransformTicks", 0);
            Scribe_Values.Look(ref attackTicksLeft, "cosmosAttackTicks", 0);
            Scribe_Values.Look(ref singStartTicksLeft, "cosmosSingStartTicks", 0);
            Scribe_Values.Look(ref singTicksLeft, "cosmosSingTicks", 0);
            Scribe_Values.Look(ref singCooldown, "cosmosSingCooldown", 0);
            Scribe_Values.Look(ref nextSingPulseTick, "cosmosNextSingPulseTick", 0);
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            activeStudier = null;
            panicDroppedThisStudy = false;
            suppressMeltdown = false;
            transformTicksLeft = 0;
            attackTicksLeft = 0;
            singStartTicksLeft = 0;
            singTicksLeft = 0;
            singCooldown = 160;
            (parent as LC_FragmentOfTheUniversePawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_StudyStart(Pawn studier)
        {
            base.Notify_StudyStart(studier);
            activeStudier = studier;
            panicDroppedThisStudy = false;
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            if (studier != null)
            {
                activeStudier = studier;
                CheckWorkerPanicDrop(studier);
            }
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            bool ok = base.Notify_StudyInterval(studier, workType);
            if (studier?.parent is Pawn p)
            {
                activeStudier = p;
                CheckWorkerPanicDrop(p);
            }
            return ok;
        }

        public override void Notify_Studied(Pawn studier, bool interrupted = false)
        {
            if (studier != null) CheckWorkerPanicDrop(studier);
            activeStudier = null;
            panicDroppedThisStudy = false;
            base.Notify_Studied(studier, interrupted);
            (parent as LC_FragmentOfTheUniversePawn)?.UpdateAnimation(force: true);
        }

        private void CheckWorkerPanicDrop(Pawn worker)
        {
            if (Escaped || panicDroppedThisStudy || worker == null || worker.Dead) return;
            bool panicked = worker.InMentalState;
            if (!panicked && LCAnomalyCore.Defs.HediffDefOf.LC_MentalDamage != null && worker.health?.hediffSet != null)
            {
                Hediff md = worker.health.hediffSet.GetFirstHediffOfDef(LCAnomalyCore.Defs.HediffDefOf.LC_MentalDamage);
                if (md != null && md.Severity >= 0.98f) panicked = true;
            }

            if (panicked)
            {
                panicDroppedThisStudy = true;
                if (parent?.MapHeld != null && parent.PositionHeld.InBounds(parent.MapHeld))
                {
                    MoteMaker.ThrowText(parent.DrawPos + new Vector3(0f, 0f, 0.55f), parent.MapHeld,
                        "LC_Cosmos_PanicDropFloat".Translate(), new Color(0.84f, 0.45f, 1.0f), 2.2f);
                }
                QliphothCountCurrent--;
            }
        }

        protected override void StudyEvent_Good(Pawn studier)
        {
            int prev = QliphothCountCurrent;
            base.StudyEvent_Good(studier);
            if (prev > 0 && QliphothCountCurrent > prev)
            {
                QliphothCountCurrent = prev;
            }
        }

        protected override void StudyEvent_Normal(Pawn studier)
        {
            base.StudyEvent_Normal(studier);
            if (!Escaped && Rand.Chance(PropsCosmos.normalDropChance))
            {
                QliphothCountCurrent--;
            }
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            if (!Rand.Chance(PropsCosmos.badDropChance))
            {
                suppressMeltdown = true;
                int prev = QliphothCountCurrent;
                try
                {
                    base.StudyEvent_Bad(studier);
                }
                finally
                {
                    suppressMeltdown = false;
                }
                if (prev > 0 && QliphothCountCurrent < prev)
                {
                    QliphothCountCurrent = prev;
                }
                return;
            }

            base.StudyEvent_Bad(studier);
        }

        protected override void QliphothMeltdown()
        {
            if (suppressMeltdown) return;
            base.QliphothMeltdown();
        }

        public override void Notify_Escaped()
        {
            activeStudier = null;
            panicDroppedThisStudy = false;
            transformTicksLeft = PropsCosmos.transformTicks;
            attackTicksLeft = 0;
            singStartTicksLeft = 0;
            singTicksLeft = 0;
            singCooldown = 140;
            base.Notify_Escaped();
            LCAbnormalitiesHelper.PlaySoundAt(FragmentOfTheUniverseDefOf.LC_Cosmos_Default, parent);
            if (parent is Pawn self && self.Spawned && self.Map != null)
            {
                FragmentOfTheUniverseVfxUtility.SpawnSongWave(self.Map, self.DrawPos, 3.2f, 36);
            }
            (parent as LC_FragmentOfTheUniversePawn)?.UpdateAnimation(force: true);
        }

        internal AnimationDef MeleeClip => FragmentOfTheUniverseDefOf.Cosmos_Attack;

        public bool TryPlayMeleeAnimation(Thing target)
        {
            if (!Escaped || parent is not LC_FragmentOfTheUniversePawn pawn || pawn.IsHeldOnPlatform) return false;
            if (IsSingLocked) return true;
            attackTicksLeft = PropsCosmos.attackAnimTicks;
            pawn.UpdateAnimation(force: true);
            return MeleeClip != null && pawn.Drawer?.renderer?.CurAnimation == MeleeClip;
        }

        public bool TryStartSing(out int lockTicks)
        {
            lockTicks = 0;
            if (!Escaped || IsTransforming || IsSingStarting || IsSinging || singCooldown > 0) return false;
            singStartTicksLeft = PropsCosmos.singStartTicks;
            singTicksLeft = 0;
            singCooldown = PropsCosmos.singCooldownTicks;
            lockTicks = PropsCosmos.singStartTicks + PropsCosmos.singDurationTicks;
            (parent as LC_FragmentOfTheUniversePawn)?.UpdateAnimation(force: true);
            return true;
        }

        private void EmitSongPulse()
        {
            if (!(parent is Pawn self) || !self.Spawned || self.Map == null) return;
            LCAbnormalitiesHelper.PlaySoundAt(FragmentOfTheUniverseDefOf.LC_Cosmos_Sing, self);
            FragmentOfTheUniverseVfxUtility.SpawnSongWave(self.Map, self.DrawPos, PropsCosmos.singRadius * 0.9f, 44);

            if (FragmentOfTheUniverseDefOf.LC_Cosmos_SongWhite == null) return;
            IReadOnlyList<Pawn> all = self.Map.mapPawns.AllPawnsSpawned;
            float rSq = PropsCosmos.singRadius * PropsCosmos.singRadius;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                Pawn target = all[i];
                if (target == null || target == self || target.Dead || !target.Spawned) continue;
                if (!(target.RaceProps?.Humanlike ?? false)) continue;
                if ((target.Position - self.Position).LengthHorizontalSquared > rSq) continue;

                float dmg = Rand.Range(PropsCosmos.singWhiteDamageMin, PropsCosmos.singWhiteDamageMax);
                target.TakeDamage(new DamageInfo(FragmentOfTheUniverseDefOf.LC_Cosmos_SongWhite, dmg, 0.25f, instigator: self));
            }
        }

        public override void TickContained()
        {
            base.TickContained();
            if (activeStudier != null && !Escaped)
            {
                CheckWorkerPanicDrop(activeStudier);
            }
        }

        public override void TickBreached()
        {
            base.TickBreached();
            if (transformTicksLeft > 0) transformTicksLeft--;
            if (attackTicksLeft > 0) TickMeleeAnimation(ref attackTicksLeft, PropsCosmos.attackAnimTicks, MeleeClip);
            if (singCooldown > 0) singCooldown--;

            if (singStartTicksLeft > 0)
            {
                singStartTicksLeft--;
                if (singStartTicksLeft == 0)
                {
                    singTicksLeft = PropsCosmos.singDurationTicks;
                    nextSingPulseTick = 1;
                }
            }
            else if (singTicksLeft > 0)
            {
                nextSingPulseTick--;
                if (nextSingPulseTick <= 0)
                {
                    EmitSongPulse();
                    nextSingPulseTick = 44;
                }
                singTicksLeft--;
            }
        }
    }
}
