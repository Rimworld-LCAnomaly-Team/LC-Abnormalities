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
    /// <summary>
    /// O-02-40 大鸟核心逻辑：
    /// 1) 每 5 名人类死亡或差结果降低计数，优结果恢复计数；
    /// 2) 收容期间驱动待机/工作/精神冲击动画与眨眼；
    /// 3) 出逃后展开黑森林停电暗域，周期性摇灯释放金光波魅惑附近人类（附带黄→橙→红头顶眼眸标记），
    ///    贴近后发动与 BigBird_Deadshot 动画严格同步的致命黑伤咬头处决与猩红群瞳裂斩特效。
    /// </summary>
    public class CompBigBird : CompLCAbnormality, ILCMapHumanlikeDeathListener
    {
        private const int AttractAnimDuration = 120;
        private const int AttractWaveTriggerRemaining = 74; // tick 46 of 120 (peak lantern swing)
        private const int DeadshotAnimDuration = 120;
        private const int DeadshotImpactRemaining = 58;     // tick 62 of 120 (exact jaw slam)
        private const int MindAttackAnimDuration = 90;

        private int observedDeathCount;
        private int enchantCooldownTicks = 120;
        private int biteCooldownTicks;

        private int studyingGraceTicks;
        private int mindAttackAnimTicks;
        private int attractAnimTicks;
        private bool attractWavePending;

        private int deadshotAnimTicks;
        private bool deadshotImpactPending;
        private Pawn deadshotTarget;

        private int walkSoundTickCounter;
        private Thing_BigBirdBlackoutAura activeBlackoutAura;

        public CompProperties_BigBird PropsBigBird => (CompProperties_BigBird)props;

        public bool IsBeingStudiedNow => studyingGraceTicks > 0 && !Escaped;

        public bool IsPerformingMindAttack => mindAttackAnimTicks > 0 && !Escaped;

        public bool IsPerformingAttract => attractAnimTicks > 0 && Escaped;

        public bool IsPerformingDeadshot => deadshotAnimTicks > 0 && Escaped;

        /// <summary>兼容旧接口，供外部判断大鸟是否处于咬头姿态。</summary>
        public bool IsBitingPose => IsPerformingDeadshot;

        /// <summary>咬头动画中巨喙大幅张开、显露深红獠牙血腔的窗口（tick 12..62）。</summary>
        public bool IsMouthOpenForDeadshot => deadshotAnimTicks > 56 && deadshotAnimTicks < 108;

        public int ObservedDeathCount => observedDeathCount;

        private void ClearTransientCombatState()
        {
            attractAnimTicks = 0;
            attractWavePending = false;
            deadshotAnimTicks = 0;
            deadshotImpactPending = false;
            deadshotTarget = null;
            mindAttackAnimTicks = 0;
            walkSoundTickCounter = 0;
            DespawnBlackoutAura();
        }

        private void EnsureBlackoutAura(Pawn self)
        {
            if (self == null || !self.Spawned || self.Map == null || !Escaped)
            {
                return;
            }

            if (activeBlackoutAura == null || activeBlackoutAura.Destroyed || activeBlackoutAura.Map != self.Map)
            {
                activeBlackoutAura = BigBirdVfxUtility.SpawnBlackoutAura(self, Mathf.Min(13.5f, PropsBigBird.enchantRadius * 0.85f));
            }
        }

        private void DespawnBlackoutAura()
        {
            if (activeBlackoutAura != null && !activeBlackoutAura.Destroyed)
            {
                activeBlackoutAura.Destroy();
            }
            activeBlackoutAura = null;
        }

        public override bool Notify_StudyInterval(CompPawnStatus studier, EAnomalyWorkType workType)
        {
            studyingGraceTicks = 90;
            bool result = base.Notify_StudyInterval(studier, workType);
            if (!result && !Escaped && mindAttackAnimTicks <= 0 && parent is Pawn self)
            {
                mindAttackAnimTicks = MindAttackAnimDuration;
                (self as LC_BigBirdPawn)?.PlayMindAttackAnimation();
                if (self.MapHeld != null)
                {
                    BigBirdVfxUtility.SpawnEnchantWave(
                        self.MapHeld,
                        self.DrawPos,
                        3.4f,
                        duration: 38,
                        color: new Color(1.0f, 0.72f, 0.18f, 0.90f),
                        intensity: 1.2f);
                }
            }

            return result;
        }

        protected override void StudyEvent_Good(Pawn studier)
        {
            base.StudyEvent_Good(studier);
            if (QliphothCountCurrent < QliphothCountMax)
            {
                QliphothCountCurrent++;
            }
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            if (!Escaped)
            {
                mindAttackAnimTicks = MindAttackAnimDuration;
                (parent as LC_BigBirdPawn)?.PlayMindAttackAnimation();
            }
            QliphothCountCurrent--;
        }

        public void NotifyHumanlikeDied(Pawn victim, Map map)
        {
            if (Escaped || parent == null || parent.Destroyed)
            {
                return;
            }

            observedDeathCount++;
            if (observedDeathCount >= PropsBigBird.deathsPerCounterDrop)
            {
                observedDeathCount = 0;
                QliphothCountCurrent--;
            }
        }

        public override void Notify_Escaped()
        {
            base.Notify_Escaped();
            studyingGraceTicks = 0;
            ClearTransientCombatState();
            enchantCooldownTicks = 75;
            biteCooldownTicks = 0;
            LCAbnormalitiesHelper.PlaySoundAt(BigBirdDefOf.LC_BigBird_Attract, parent);

            if (parent is Pawn self && self.Spawned && self.Map != null)
            {
                EnsureBlackoutAura(self);
                BigBirdVfxUtility.SpawnEnchantWave(self.Map, self.DrawPos, 7.5f, duration: 48, intensity: 1.4f);
            }

            (parent as LC_BigBirdPawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            studyingGraceTicks = 0;
            ClearTransientCombatState();
            ClearAllEnchantments(parent?.MapHeld);
            (parent as LC_BigBirdPawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            ClearTransientCombatState();
            ClearAllEnchantments(prevMap);
            base.Notify_Killed(prevMap, dinfo);
        }

        public override void TickContained()
        {
            base.TickContained();
            if (studyingGraceTicks > 0)
            {
                studyingGraceTicks--;
            }
            if (mindAttackAnimTicks > 0)
            {
                mindAttackAnimTicks--;
            }
        }

        public override void TickBreached()
        {
            base.TickBreached();
            if (!Escaped || !(parent is Pawn pawn) || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
            {
                return;
            }

            LC_BigBirdPawn birdPawn = pawn as LC_BigBirdPawn;
            EnsureBlackoutAura(pawn);

            if (biteCooldownTicks > 0)
            {
                biteCooldownTicks--;
            }

            // 1. Active Deadshot decapitation bite sequence (highest priority)
            if (deadshotAnimTicks > 0)
            {
                deadshotAnimTicks--;
                if (deadshotTarget != null && deadshotTarget.Spawned && deadshotTarget.Map == pawn.Map)
                {
                    birdPawn?.FaceCellHorizontal(deadshotTarget.Position);
                }

                if (deadshotImpactPending && deadshotAnimTicks <= DeadshotImpactRemaining)
                {
                    deadshotImpactPending = false;
                    ApplyDeadshotImpact(pawn, deadshotTarget);
                }

                if (deadshotAnimTicks <= 0)
                {
                    deadshotTarget = null;
                }
                return;
            }

            // 2. Active Attract lantern-lure sequence
            if (attractAnimTicks > 0)
            {
                attractAnimTicks--;
                if (attractWavePending && attractAnimTicks <= AttractWaveTriggerRemaining)
                {
                    attractWavePending = false;
                    EmitLanternEnchantment(pawn);
                }
                return;
            }

            // 3. Heavy lumbering footstep audio synced with BigBird_Walk (96t cycle -> step every 48t)
            if (pawn.pather?.Moving == true)
            {
                walkSoundTickCounter++;
                if (walkSoundTickCounter >= 48)
                {
                    walkSoundTickCounter = 0;
                    LCAbnormalitiesHelper.PlaySoundAt(BigBirdDefOf.LC_BigBird_Walk, pawn);
                }
            }
            else
            {
                walkSoundTickCounter = 24;
            }

            // 4. Check for biteable prey in jaws range
            if (biteCooldownTicks <= 0)
            {
                Pawn prey = FindBiteablePrey(pawn);
                if (prey != null)
                {
                    StartDeadshotSequence(pawn, prey);
                    return;
                }
            }

            // 5. Periodic lantern enchantment wave
            enchantCooldownTicks--;
            if (enchantCooldownTicks <= 0)
            {
                enchantCooldownTicks = PropsBigBird.enchantIntervalTicks;
                StartAttractSequence(pawn);
            }
        }

        private void StartAttractSequence(Pawn self)
        {
            attractAnimTicks = AttractAnimDuration;
            attractWavePending = true;
            self.pather?.StopDead();
            LCAbnormalitiesHelper.PlaySoundAt(BigBirdDefOf.LC_BigBird_Attract, self);
            (self as LC_BigBirdPawn)?.PlayAttractAnimation();
        }

        private void StartDeadshotSequence(Pawn self, Pawn victim)
        {
            deadshotAnimTicks = DeadshotAnimDuration;
            deadshotImpactPending = true;
            deadshotTarget = victim;
            biteCooldownTicks = 150;
            self.pather?.StopDead();

            LC_BigBirdPawn birdPawn = self as LC_BigBirdPawn;
            if (birdPawn != null)
            {
                birdPawn.FaceCellHorizontal(victim.Position);
                birdPawn.PlayDeadshotAnimation();
            }

            // Ominous dark gaze windup aura gathering around the target before the jaws slam shut
            if (victim.Spawned && victim.Map != null)
            {
                BigBirdVfxUtility.SpawnBiteBurst(victim.Map, victim.DrawPos, scale: 2.6f, duration: 52, windup: true);
            }
        }

        private Pawn FindBiteablePrey(Pawn self)
        {
            if (self?.Map == null)
            {
                return null;
            }

            Pawn best = null;
            float bestDist = PropsBigBird.biteRange;
            IReadOnlyList<Pawn> pawns = self.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p == self || p.Dead || p.Destroyed || !(p.RaceProps?.Humanlike ?? false))
                {
                    continue;
                }

                float d = p.Position.DistanceTo(self.Position);
                if (d <= bestDist)
                {
                    // 优先咬杀已被魅惑的目标
                    bool enchanted = BigBirdDefOf.LC_BigBirdEnchanted != null
                        && (p.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_BigBirdEnchanted) ?? false);
                    if (enchanted || best == null)
                    {
                        bestDist = d;
                        best = p;
                    }
                }
            }

            return best;
        }

        public int EmitLanternEnchantment(Pawn self)
        {
            if (self == null || !self.Spawned || self.Map == null || BigBirdDefOf.LC_BigBirdEnchanted == null)
            {
                return 0;
            }

            Map map = self.Map;
            IntVec3 pos = self.Position;
            float radiusSq = PropsBigBird.enchantRadius * PropsBigBird.enchantRadius;

            // Custom GLSL expanding golden-amber hypnotic lantern pulse wave!
            BigBirdVfxUtility.SpawnEnchantWave(map, self.DrawPos, PropsBigBird.enchantRadius, duration: 60, intensity: 1.55f);

            int affected = 0;
            List<Pawn> pawns = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn target = pawns[i];
                if (target == null || target.Dead || target.Downed || !(target.RaceProps?.Humanlike ?? false))
                {
                    continue;
                }

                if ((target.Position - pos).LengthHorizontalSquared > radiusSq)
                {
                    continue;
                }

                if (target.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_BigBirdEnchanted) == true)
                {
                    continue;
                }

                Hediff h = LCAbnormalitiesHelper.ApplyOrRefreshHediff(target, BigBirdDefOf.LC_BigBirdEnchanted, 1f);
                if (h is HediffWithComps hwc)
                {
                    HediffComp_BigBirdEnchanted comp = hwc.TryGetComp<HediffComp_BigBirdEnchanted>();
                    if (comp != null)
                    {
                        comp.bigBird = self;
                        comp.EnsureEyeMark();
                    }
                }

                if (BigBirdDefOf.LC_BigBirdApproach != null && target.jobs != null)
                {
                    Verse.AI.Job approachJob = JobMaker.MakeJob(BigBirdDefOf.LC_BigBirdApproach, self);
                    target.jobs.TryTakeOrderedJob(approachJob, JobTag.Misc);
                }

                Messages.Message(
                    "LC_BigBird_EnchantedMsg".Translate(target.LabelShortCap),
                    target,
                    MessageTypeDefOf.ThreatSmall,
                    historical: false);
                affected++;
            }

            return affected;
        }

        private void ApplyDeadshotImpact(Pawn self, Pawn victim)
        {
            if (self == null || !self.Spawned || self.Map == null)
            {
                return;
            }

            // Re-acquire closest prey if original stepped slightly away during windup
            if (victim == null || victim.Dead || victim.Destroyed || !victim.Spawned || victim.Map != self.Map
                || victim.Position.DistanceTo(self.Position) > PropsBigBird.biteRange + 1.4f)
            {
                victim = FindBiteablePrey(self);
            }

            if (victim == null)
            {
                return;
            }

            ExecuteDecapitation(self, victim);
        }

        public void ExecuteDecapitation(Pawn self, Pawn victim)
        {
            if (self == null || victim == null || victim.Dead || victim.Destroyed)
            {
                return;
            }

            if (deadshotAnimTicks <= 0)
            {
                deadshotAnimTicks = 58;
            }

            SoundDef s = Rand.Bool ? BigBirdDefOf.LC_BigBird_Dead1 : BigBirdDefOf.LC_BigBird_Dead2;
            LCAbnormalitiesHelper.PlaySoundAt(s, victim);

            // Violent crimson-eye obsidian decapitation burst VFX + camera shake
            if (victim.Spawned && victim.Map != null)
            {
                BigBirdVfxUtility.SpawnBiteBurst(victim.Map, victim.DrawPos, scale: 3.4f, duration: 40, windup: false);
            }

            BodyPartRecord headPart = null;
            if (victim.health?.hediffSet != null)
            {
                foreach (BodyPartRecord part in victim.health.hediffSet.GetNotMissingParts())
                {
                    if (part.def == BodyPartDefOf.Head || part.def == BodyPartDefOf.Neck)
                    {
                        headPart = part;
                        break;
                    }
                }
            }

            DamageInfo dinfo = new DamageInfo(
                LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage,
                PropsBigBird.biteDamage,
                0.90f,
                instigator: self,
                hitPart: headPart);
            victim.TakeDamage(dinfo);

            Messages.Message(
                "LC_BigBird_BiteMsg".Translate(victim.LabelShortCap),
                new LookTargets(victim.PositionHeld, victim.MapHeld),
                MessageTypeDefOf.ThreatBig,
                historical: false);
        }

        private static void ClearAllEnchantments(Map map)
        {
            if (map?.mapPawns == null || BigBirdDefOf.LC_BigBirdEnchanted == null)
            {
                return;
            }

            List<Pawn> pawns = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                Hediff h = p?.health?.hediffSet?.GetFirstHediffOfDef(BigBirdDefOf.LC_BigBirdEnchanted);
                if (h != null)
                {
                    p.health.RemoveHediff(h);
                }
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref observedDeathCount, "bbObservedDeathCount", 0);
            Scribe_Values.Look(ref enchantCooldownTicks, "bbEnchantCooldownTicks", 120);
            Scribe_Values.Look(ref biteCooldownTicks, "bbBiteCooldownTicks", 0);
            Scribe_Values.Look(ref studyingGraceTicks, "bbStudyingGraceTicks", 0);
            Scribe_Values.Look(ref mindAttackAnimTicks, "bbMindAttackAnimTicks", 0);
            Scribe_Values.Look(ref attractAnimTicks, "bbAttractAnimTicks", 0);
            Scribe_Values.Look(ref attractWavePending, "bbAttractWavePending", false);
            Scribe_Values.Look(ref deadshotAnimTicks, "bbDeadshotAnimTicks", 0);
            Scribe_Values.Look(ref deadshotImpactPending, "bbDeadshotImpactPending", false);
            Scribe_References.Look(ref deadshotTarget, "bbDeadshotTarget");
        }
    }
}
