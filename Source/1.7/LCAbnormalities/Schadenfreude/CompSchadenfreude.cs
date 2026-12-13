using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Damage;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// O-05-76 幸灾乐祸核心逻辑（对齐解包 LookAtMe.txt 动画序列与脑叶 Wiki）：
    /// 1. 作业期间玩家摄像机不可注视它，持续注视约 3.5 秒即伴随锁孔警戒光圈扣除逆卡巴拉计数器（上限 2）；
    /// 2. 突破收容后，处于玩家视野内时会弹开机械钻腿与血肉高速追杀目标（R 1.2 / W 0.5 / B 1.0 / P 1.5），
    ///    具备机械钻腿穿刺与三段式双电锯狂暴切割（蓄力预警 -> 3 秒高频范围切割 -> 收锯）；
    ///    移出玩家视野后会立即中断一切攻击动作、缩回铁盒静止并切换高防御抗性（R 0.6 / W 0.2 / B 0.5 / P 0.7）。
    /// </summary>
    public class CompSchadenfreude : CompLCAbnormality
    {
        private int lastStudyingTick = -999;
        private int watchedWorkTicks;
        private bool workWarningSent;
        private bool droppedThisWork;
        private bool isWatchedActive;
        private int attackCooldown;
        private int spinCooldown;
        private int transformTicksLeft;
        private int drillAttackTicksLeft;
        private int sawWindupTicksLeft;
        private int sawSpinTicksLeft;
        private int sawRetractTicksLeft;
        private bool drillStrikeDelivered;
        private Pawn pendingDrillTarget;
        private bool? testWatchOverride;

        private Thing_SchadenfreudeWatchAura activeWatchAura;
        private Thing_SchadenfreudeSawVortex activeSawVortex;

        public CompProperties_Schadenfreude PropsSchaden => (CompProperties_Schadenfreude)props;

        public bool IsWatchedActive => isWatchedActive;

        public int WatchedWorkTicks => watchedWorkTicks;

        public float WatchedWorkProgress => PropsSchaden.watchedWorkDropTicks > 0
            ? Mathf.Clamp01(watchedWorkTicks / (float)PropsSchaden.watchedWorkDropTicks)
            : 0f;

        public float SawWindupProgress => PropsSchaden.sawWindupTicks > 0 && sawWindupTicksLeft > 0
            ? Mathf.Clamp01(1f - sawWindupTicksLeft / (float)PropsSchaden.sawWindupTicks)
            : 0f;

        public bool IsWatchedDuringStudy => !Escaped && watchedWorkTicks > 0;

        public bool IsTransforming => Escaped && isWatchedActive && transformTicksLeft > 0;

        public bool IsDrillAttacking => Escaped && isWatchedActive && drillAttackTicksLeft > 0;

        public bool IsSawWindingUp => Escaped && isWatchedActive && sawWindupTicksLeft > 0;

        public bool IsSawSpinning => Escaped && isWatchedActive && sawSpinTicksLeft > 0;

        public bool IsSawRetracting => Escaped && isWatchedActive && sawRetractTicksLeft > 0;

        public bool IsSawAttacking => IsSawWindingUp || IsSawSpinning;

        public bool AreSawsVisible => IsSawWindingUp || IsSawSpinning || IsSawRetracting;

        public bool IsActionLocked => IsTransforming || IsDrillAttacking || AreSawsVisible;

        /// <summary>仅供自动化验证显式模拟“视野内/视野外”状态。</summary>
        public void SetTestWatchOverride(bool? forced)
        {
            testWatchOverride = forced;
        }

        public bool IsWatchedByCamera()
        {
            if (testWatchOverride.HasValue)
            {
                return testWatchOverride.Value;
            }

            if (parent == null || parent.MapHeld == null || Find.CameraDriver == null || !parent.PositionHeld.IsValid)
            {
                return false;
            }

            if (WorldRendererUtility.WorldSelected || Find.CurrentMap != parent.MapHeld)
            {
                return false;
            }

            return Find.CameraDriver.CurrentViewRect.ExpandedBy(1).Contains(parent.PositionHeld);
        }

        private void ClearTransientFx()
        {
            if (activeWatchAura != null && !activeWatchAura.Destroyed)
            {
                activeWatchAura.Destroy();
            }
            activeWatchAura = null;

            if (activeSawVortex != null && !activeSawVortex.Destroyed)
            {
                activeSawVortex.Destroy();
            }
            activeSawVortex = null;
        }

        private void ClearCombatStages()
        {
            transformTicksLeft = 0;
            drillAttackTicksLeft = 0;
            sawWindupTicksLeft = 0;
            sawSpinTicksLeft = 0;
            sawRetractTicksLeft = 0;
            drillStrikeDelivered = false;
            pendingDrillTarget = null;
            ClearTransientFx();
        }

        public override void Notify_Holded()
        {
            base.Notify_Holded();
            isWatchedActive = false;
            watchedWorkTicks = 0;
            workWarningSent = false;
            droppedThisWork = false;
            lastStudyingTick = -999;
            ClearCombatStages();
            (parent as LC_SchadenfreudePawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Studying(Pawn studier)
        {
            base.Notify_Studying(studier);
            if (Find.TickManager != null)
            {
                lastStudyingTick = Find.TickManager.TicksGame;
            }

            if (!workWarningSent && parent?.MapHeld != null && parent.PositionHeld.IsValid)
            {
                workWarningSent = true;
                Messages.Message(
                    "LC_Schadenfreude_WorkWarning".Translate(),
                    new LookTargets(parent.PositionHeld, parent.MapHeld),
                    MessageTypeDefOf.CautionInput,
                    historical: false);
            }
        }

        public override void Notify_Studied(Pawn studier, bool interrupted = false)
        {
            watchedWorkTicks = 0;
            workWarningSent = false;
            droppedThisWork = false;
            lastStudyingTick = -999;
            ClearTransientFx();
            base.Notify_Studied(studier, interrupted);
            (parent as LC_SchadenfreudePawn)?.UpdateAnimation(force: true);
        }

        protected override void StudyEvent_Bad(Pawn studier)
        {
            base.StudyEvent_Bad(studier);
            QliphothCountCurrent--;
        }

        public override void Notify_Escaped()
        {
            base.Notify_Escaped();
            ClearCombatStages();
            isWatchedActive = IsWatchedByCamera();
            attackCooldown = 45;
            spinCooldown = 180;
            watchedWorkTicks = 0;
            workWarningSent = false;
            droppedThisWork = false;

            if (isWatchedActive)
            {
                transformTicksLeft = PropsSchaden.transformDurationTicks;
            }

            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Transform, parent);
            if (parent is Pawn self && self.Spawned && self.Map != null)
            {
                SchadenfreudeVfxUtility.SpawnKeyholePulse(self.Map, self.DrawPos, scale: 3.5f, lifeTicks: 28, withEyeMedallion: true);
            }

            (parent as LC_SchadenfreudePawn)?.UpdateAnimation(force: true);
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            isWatchedActive = false;
            ClearCombatStages();
            // DyingSchadenfreude handles authentic Dead1/Dead2 audio & dissolution VFX
            base.Notify_Killed(prevMap, dinfo);
        }

        public override void TickContained()
        {
            base.TickContained();
            if (parent == null || parent.Destroyed || Escaped || Find.TickManager == null)
            {
                return;
            }

            bool studyingNow = Find.TickManager.TicksGame - lastStudyingTick <= 5;
            if (!studyingNow)
            {
                if (watchedWorkTicks > 0)
                {
                    watchedWorkTicks = 0;
                    ClearTransientFx();
                }
                workWarningSent = false;
                droppedThisWork = false;
                return;
            }

            if (IsWatchedByCamera())
            {
                watchedWorkTicks++;
                if (parent is Pawn pawn && (activeWatchAura == null || activeWatchAura.Destroyed || activeWatchAura.Map != pawn.MapHeld))
                {
                    activeWatchAura = SchadenfreudeVfxUtility.SpawnWatchAura(pawn, sawTelegraphMode: false);
                }

                if (!droppedThisWork && watchedWorkTicks >= PropsSchaden.watchedWorkDropTicks)
                {
                    droppedThisWork = true;
                    watchedWorkTicks = 0;
                    ClearTransientFx();
                    LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Transform, parent);
                    if (parent.MapHeld != null && parent.PositionHeld.InBounds(parent.MapHeld))
                    {
                        SchadenfreudeVfxUtility.SpawnKeyholePulse(
                            parent.MapHeld,
                            parent.PositionHeld.ToVector3Shifted(),
                            scale: 3.4f,
                            lifeTicks: 26,
                            withEyeMedallion: true);
                    }
                    Messages.Message(
                        "LC_Schadenfreude_WatchedWorkDropMsg".Translate(parent.LabelCap),
                        new LookTargets(parent.PositionHeld, parent.MapHeld),
                        MessageTypeDefOf.NegativeEvent,
                        historical: false);
                    QliphothCountCurrent--;
                }
            }
            else if (watchedWorkTicks > 0)
            {
                watchedWorkTicks = Mathf.Max(0, watchedWorkTicks - 2);
                if (watchedWorkTicks == 0)
                {
                    ClearTransientFx();
                }
            }
        }

        public override void TickBreached()
        {
            base.TickBreached();
            if (!(parent is Pawn pawn) || pawn.Dead || pawn.Destroyed || !pawn.Spawned || pawn.Map == null)
            {
                return;
            }

            bool watched = IsWatchedByCamera();
            if (watched != isWatchedActive)
            {
                isWatchedActive = watched;
                if (watched)
                {
                    ClearCombatStages();
                    transformTicksLeft = PropsSchaden.transformDurationTicks;
                    LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Transform, pawn);
                    SchadenfreudeVfxUtility.SpawnKeyholePulse(pawn.Map, pawn.DrawPos, scale: 3.4f, lifeTicks: 24, withEyeMedallion: true);
                    (pawn as LC_SchadenfreudePawn)?.PlayTransformAnimation();
                }
                else
                {
                    ClearCombatStages();
                    pawn.pather?.StopDead();
                    pawn.jobs?.StopAll(ifLayingKeepLaying: false);
                    LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_SkillEnd, pawn);
                    (pawn as LC_SchadenfreudePawn)?.UpdateAnimation(force: true);
                }
            }

            if (!isWatchedActive)
            {
                return;
            }

            if (attackCooldown > 0) attackCooldown--;
            if (spinCooldown > 0) spinCooldown--;

            // Stage 0: Spring-open Transform
            if (transformTicksLeft > 0)
            {
                pawn.pather?.StopDead();
                transformTicksLeft--;
                return;
            }

            // Stage 1: Twin Chainsaw Windup (special1)
            if (sawWindupTicksLeft > 0)
            {
                pawn.pather?.StopDead();
                sawWindupTicksLeft--;
                if (activeWatchAura == null || activeWatchAura.Destroyed || activeWatchAura.Map != pawn.Map)
                {
                    activeWatchAura = SchadenfreudeVfxUtility.SpawnWatchAura(pawn, sawTelegraphMode: true);
                }
                if (sawWindupTicksLeft % 10 == 0)
                {
                    FleckMaker.ThrowMicroSparks(pawn.DrawPos + new Vector3(Rand.Range(-0.9f, 0.9f), 0f, Rand.Range(-0.5f, 0.5f)), pawn.Map);
                }
                if (sawWindupTicksLeft == 0)
                {
                    StartSawSpinRampage(pawn);
                }
                return;
            }

            // Stage 2: Twin Chainsaw High-Frequency Shredding Rampage (special2, ~3.0s)
            if (sawSpinTicksLeft > 0)
            {
                pawn.pather?.StopDead();
                StepSawSpinRampage(pawn);
                return;
            }

            // Stage 3: Twin Chainsaw Retract (special3)
            if (sawRetractTicksLeft > 0)
            {
                pawn.pather?.StopDead();
                sawRetractTicksLeft--;
                return;
            }

            // Stage 4: Mechanical Drill-Leg Thrust Swing (attack1/attack2)
            if (drillAttackTicksLeft > 0)
            {
                pawn.pather?.StopDead();
                drillAttackTicksLeft--;
                if (!drillStrikeDelivered && drillAttackTicksLeft <= PropsSchaden.drillAttackDurationTicks - 24)
                {
                    drillStrikeDelivered = true;
                    DeliverDrillStrikeImpact(pawn);
                }
                return;
            }

            Pawn target = LCAbnormalitiesHelper.FindNearestHumanlike(pawn.Map, pawn.Position, 60f, p => p != pawn);
            if (target == null)
            {
                return;
            }

            float dist = pawn.Position.DistanceTo(target.Position);
            if (dist <= PropsSchaden.spinRadius && spinCooldown <= 0)
            {
                BeginSawSpinWindup(pawn);
            }
            else if (dist <= 2.6f && attackCooldown <= 0)
            {
                BeginDrillStrike(pawn, target);
            }
        }

        private void BeginDrillStrike(Pawn self, Pawn target)
        {
            attackCooldown = PropsSchaden.attackCooldownTicks;
            drillAttackTicksLeft = PropsSchaden.drillAttackDurationTicks;
            drillStrikeDelivered = false;
            pendingDrillTarget = target;
            self.pather?.StopDead();
            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Attack, self);
            (self as LC_SchadenfreudePawn)?.PlayDrillAttackAnimation();
        }

        private void DeliverDrillStrikeImpact(Pawn self)
        {
            if (self == null || !self.Spawned || self.Map == null)
            {
                return;
            }

            Pawn target = pendingDrillTarget;
            if (target == null || target.Dead || target.Destroyed || !target.Spawned || target.Map != self.Map
                || target.Position.DistanceTo(self.Position) > 3.2f)
            {
                target = LCAbnormalitiesHelper.FindNearestHumanlike(self.Map, self.Position, 3.0f, p => p != self);
            }

            pendingDrillTarget = null;
            if (target == null)
            {
                return;
            }

            Vector3 fromPos = self.DrawPos;
            Vector3 toPos = target.DrawPos;
            float yaw = (toPos - fromPos).AngleFlat();

            SchadenfreudeVfxUtility.SpawnDrillThrust(self.Map, fromPos, toPos, lifeTicks: 18);
            if (!LCCombatAccuracy.RollDirectAttack(self, target))
                return;

            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Blood, target);
            SchadenfreudeVfxUtility.SpawnBloodBurst(self.Map, toPos, yaw, scale: 1.15f, lifeTicks: 18);
            FleckMaker.ThrowMicroSparks(toPos, self.Map);

            target.TakeDamage(new DamageInfo(
                LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                Rand.Range(15f, 20f),
                0.45f,
                yaw,
                instigator: self));
        }

        private void BeginSawSpinWindup(Pawn self)
        {
            spinCooldown = PropsSchaden.spinCooldownTicks;
            attackCooldown = PropsSchaden.attackCooldownTicks;
            sawWindupTicksLeft = PropsSchaden.sawWindupTicks;
            self.pather?.StopDead();
            ClearTransientFx();
            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_SkillStart, self);
            activeWatchAura = SchadenfreudeVfxUtility.SpawnWatchAura(self, sawTelegraphMode: true);
            (self as LC_SchadenfreudePawn)?.PlaySawWindupAnimation();
        }

        private void StartSawSpinRampage(Pawn self)
        {
            if (activeWatchAura != null && !activeWatchAura.Destroyed)
            {
                activeWatchAura.Destroy();
            }
            activeWatchAura = null;

            sawSpinTicksLeft = PropsSchaden.sawSpinDurationTicks;
            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Skill, self);
            SchadenfreudeVfxUtility.SpawnKeyholePulse(self.Map, self.DrawPos, scale: PropsSchaden.spinRadius * 2.1f, lifeTicks: 24, withEyeMedallion: true);
            activeSawVortex = SchadenfreudeVfxUtility.SpawnSawVortex(self);
            (self as LC_SchadenfreudePawn)?.PlaySawSpinAnimation();

            if (Find.CurrentMap == self.Map && Find.CameraDriver != null)
            {
                Find.CameraDriver.shaker.DoShake(0.32f);
            }
        }

        private void StepSawSpinRampage(Pawn self)
        {
            sawSpinTicksLeft--;
            Map map = self.Map;
            if (map == null)
            {
                sawSpinTicksLeft = 0;
                return;
            }

            if (activeSawVortex == null || activeSawVortex.Destroyed || activeSawVortex.Map != map)
            {
                activeSawVortex = SchadenfreudeVfxUtility.SpawnSawVortex(self);
            }

            // Re-trigger chainsaw roar periodically across the 3-second rampage
            if (sawSpinTicksLeft > 0 && sawSpinTicksLeft % 58 == 0)
            {
                LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Skill, self);
            }

            // High-frequency serrated Red shredding every 18 ticks (~0.3s -> 10 rapid cuts over 3.0s)
            if (sawSpinTicksLeft % 18 == 0)
            {
                float pulseDmg = Mathf.Max(3.5f, PropsSchaden.spinDamage * 0.24f);
                List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                for (int i = 0; i < candidates.Count; i++)
                {
                    Pawn victim = candidates[i];
                    if (victim == null || victim == self || victim.Dead || victim.Destroyed || !victim.Spawned)
                    {
                        continue;
                    }

                    if (!(victim.RaceProps?.Humanlike ?? false))
                    {
                        continue;
                    }

                    if (victim.Position.DistanceTo(self.Position) <= PropsSchaden.spinRadius)
                    {
                        Vector3 vPos = victim.DrawPos;
                        float yaw = (vPos - self.DrawPos).AngleFlat();
                        victim.TakeDamage(new DamageInfo(
                            LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                            pulseDmg,
                            0.50f,
                            yaw,
                            instigator: self));
                        SchadenfreudeVfxUtility.SpawnGazeSlash(map, vPos, yaw + Rand.Range(-45f, 45f), scale: 1.55f, flipSweep: Rand.Bool, lifeTicks: 11);
                        SchadenfreudeVfxUtility.SpawnBloodBurst(map, vPos, yaw, scale: 0.90f, lifeTicks: 14);
                        FleckMaker.ThrowMicroSparks(vPos, map);
                    }
                }
            }

            if (sawSpinTicksLeft <= 0)
            {
                sawRetractTicksLeft = PropsSchaden.sawRetractTicks;
                LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_SkillEnd, self);
                (self as LC_SchadenfreudePawn)?.PlaySawRetractAnimation();
            }
        }

        public override string GetPlatformInspectString()
        {
            return IsWatchedByCamera()
                ? "LC_Schadenfreude_InspectWatched".Translate()
                : "LC_Schadenfreude_InspectUnwatched".Translate();
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref watchedWorkTicks, "sfWatchedWorkTicks", 0);
            Scribe_Values.Look(ref isWatchedActive, "sfIsWatchedActive", false);
            Scribe_Values.Look(ref attackCooldown, "sfAttackCooldown", 0);
            Scribe_Values.Look(ref spinCooldown, "sfSpinCooldown", 0);
            Scribe_Values.Look(ref transformTicksLeft, "sfTransformTicksLeft", 0);
            Scribe_Values.Look(ref drillAttackTicksLeft, "sfDrillAttackTicksLeft", 0);
            Scribe_Values.Look(ref sawWindupTicksLeft, "sfSawWindupTicksLeft", 0);
            Scribe_Values.Look(ref sawSpinTicksLeft, "sfSawSpinTicksLeft", 0);
            Scribe_Values.Look(ref sawRetractTicksLeft, "sfSawRetractTicksLeft", 0);
            Scribe_Values.Look(ref drillStrikeDelivered, "sfDrillStrikeDelivered", false);
        }
    }
}
