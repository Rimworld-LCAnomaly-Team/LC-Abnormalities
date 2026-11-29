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
    /// 精灵盛宴异想体 Pawn：
    /// 驱动连续亚刻插值 Spine 时钟，精准同步 Idle（Default 3.0s）、Work（1.15x）、GiveFairy（Give_fairy 2.167s）与 Feast（1.25x 猩红狂喜）状态机。
    /// </summary>
    public class LC_FairyFestivalPawn : LC_StandardEntityPawn
    {
        private const float DefaultClipDuration = 3.0f;
        private const float GiveFairyClipDuration = 2.1667f;

        private int oneShotAnimStartTick = -1;
        private int oneShotAnimEndTick = -1;
        private bool oneShotIsFeast;
        private int lastWorkingTick = -999999;

        private bool idlePhaseInitialized;
        private float continuousIdlePhase;
        private int lastClockTick = -1;
        private float lastTickRealtime = -1f;

        public CompFairyFestival FairyComp => EntityComp as CompFairyFestival;

        public bool OneShotPlaying => Find.TickManager != null && oneShotAnimEndTick > Find.TickManager.TicksGame;

        public bool IsGivingFairyNow => OneShotPlaying && !oneShotIsFeast;

        public bool IsFeastingNow => OneShotPlaying && oneShotIsFeast;

        public bool IsWorkingNow => Find.TickManager != null && (Find.TickManager.TicksGame - lastWorkingTick) <= 12;

        /// <summary>还原 Spine Give_fairy 口型切换：前 28t 与末尾 12t 显示微笑猫嘴 mouth2，中段张口 mouth1。</summary>
        public bool ShouldShowSmileMouth
        {
            get
            {
                if (!IsGivingFairyNow || Find.TickManager == null)
                {
                    return false;
                }

                int elapsed = Find.TickManager.TicksGame - oneShotAnimStartTick;
                return elapsed < 28 || elapsed >= 118;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref oneShotAnimStartTick, "ffOneShotStartTick", -1);
            Scribe_Values.Look(ref oneShotAnimEndTick, "ffOneShotEndTick", -1);
            Scribe_Values.Look(ref oneShotIsFeast, "ffOneShotIsFeast", false);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            EnsureClockInitialized();
            UpdateAnimation();
        }

        protected override void Tick()
        {
            base.Tick();
            if (!Destroyed)
            {
                AdvanceSpineClock();
                UpdateAnimation();
                EmitAmbientShimmer();
            }
        }

        public override void TickHolded()
        {
            base.TickHolded();
            AdvanceSpineClock();
            UpdateAnimation();
            EmitAmbientShimmer();
        }

        private void EnsureClockInitialized()
        {
            if (!idlePhaseInitialized)
            {
                idlePhaseInitialized = true;
                continuousIdlePhase = ((Mathf.Abs(thingIDNumber) * 0.6180339f) % 1f) * DefaultClipDuration;
            }
        }

        private void AdvanceSpineClock()
        {
            EnsureClockInitialized();
            if (Find.TickManager == null)
            {
                return;
            }

            int ticksGame = Find.TickManager.TicksGame;
            if (ticksGame == lastClockTick)
            {
                return;
            }

            int deltaTicks = lastClockTick >= 0 ? Mathf.Clamp(ticksGame - lastClockTick, 1, 12) : 1;
            lastClockTick = ticksGame;
            lastTickRealtime = Time.realtimeSinceStartup;

            if (!OneShotPlaying)
            {
                float speed = IsWorkingNow ? 1.15f : 1.0f;
                continuousIdlePhase = Mathf.Repeat(continuousIdlePhase + (deltaTicks / 60f) * speed, DefaultClipDuration);
            }
        }

        public void GetSpinePlaybackState(out FairySpineAnimKind animKind, out float animTime, out bool feastMode)
        {
            EnsureClockInitialized();

            float subTick = 0f;
            if (Find.TickManager != null && !Find.TickManager.Paused && lastTickRealtime > 0f)
            {
                float elapsedReal = Time.realtimeSinceStartup - lastTickRealtime;
                float rate = Find.TickManager.TickRateMultiplier;
                subTick = Mathf.Clamp(elapsedReal * rate, 0f, 1f / 60f);
            }

            if (OneShotPlaying && Find.TickManager != null)
            {
                float elapsed = ((Find.TickManager.TicksGame - oneShotAnimStartTick) / 60f) + subTick;
                if (oneShotIsFeast)
                {
                    animKind = FairySpineAnimKind.GiveFairy;
                    animTime = Mathf.Repeat(Mathf.Max(0f, elapsed) * 1.25f, GiveFairyClipDuration);
                    feastMode = true;
                    return;
                }

                if (elapsed < GiveFairyClipDuration)
                {
                    animKind = FairySpineAnimKind.GiveFairy;
                    animTime = Mathf.Clamp(elapsed, 0f, GiveFairyClipDuration);
                    feastMode = false;
                    return;
                }
            }

            float idleSpeed = IsWorkingNow ? 1.15f : 1.0f;
            animKind = FairySpineAnimKind.Default;
            animTime = Mathf.Repeat(continuousIdlePhase + subTick * idleSpeed, DefaultClipDuration);
            feastMode = false;
        }

        public void NotifyWorkingTick()
        {
            if (Find.TickManager != null)
            {
                lastWorkingTick = Find.TickManager.TicksGame;
            }

            if (!OneShotPlaying && FairyFestivalDefOf.FairyFestival_Work != null)
            {
                SetAnimationIfNeeded(FairyFestivalDefOf.FairyFestival_Work);
            }
        }

        public void PlayGiveFairyAnimation()
        {
            AnimationDef anim = FairyFestivalDefOf.FairyFestival_GiveFairy;
            if (anim == null || Find.TickManager == null)
            {
                return;
            }

            oneShotIsFeast = false;
            oneShotAnimStartTick = Find.TickManager.TicksGame;
            oneShotAnimEndTick = oneShotAnimStartTick + anim.durationTicks;
            lastTickRealtime = Time.realtimeSinceStartup;
            SetAnimationIfNeeded(anim);
        }

        public void PlayFeastAnimation()
        {
            AnimationDef anim = FairyFestivalDefOf.FairyFestival_Feast;
            if (anim == null || Find.TickManager == null)
            {
                return;
            }

            oneShotIsFeast = true;
            oneShotAnimStartTick = Find.TickManager.TicksGame;
            oneShotAnimEndTick = oneShotAnimStartTick + anim.durationTicks;
            lastTickRealtime = Time.realtimeSinceStartup;
            SetAnimationIfNeeded(anim);
        }

        private void EmitAmbientShimmer()
        {
            if (!IsFeastingNow)
            {
                return;
            }

            Map map = MapHeld;
            if (map == null || Find.TickManager == null)
            {
                return;
            }

            if (((Find.TickManager.TicksGame + thingIDNumber * 17) % 14) != 0)
            {
                return;
            }

            IntVec3 pos = PositionHeld;
            if (!pos.InBounds(map))
            {
                return;
            }

            Vector3 drawPos = Spawned ? DrawPos.Yto0() : pos.ToVector3Shifted().Yto0();
            Vector3 offset = new Vector3(Rand.Range(-0.55f, 0.55f), 0f, Rand.Range(-0.20f, 0.65f));
            FleckMaker.ThrowDustPuffThick(drawPos + offset, map, 0.68f, new Color(0.92f, 0.16f, 0.20f));
        }

        private void UpdateAnimation()
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            if (oneShotAnimEndTick >= 0)
            {
                if (OneShotPlaying)
                {
                    AnimationDef target = oneShotIsFeast
                        ? FairyFestivalDefOf.FairyFestival_Feast
                        : FairyFestivalDefOf.FairyFestival_GiveFairy;
                    if (target != null)
                    {
                        SetAnimationIfNeeded(target);
                    }
                    return;
                }

                if (!oneShotIsFeast)
                {
                    // Seamless transition: Give_fairy ends in closed-wing pose matching Default t=0
                    continuousIdlePhase = 0f;
                }
                oneShotAnimStartTick = -1;
                oneShotAnimEndTick = -1;
                oneShotIsFeast = false;
            }

            if (IsWorkingNow && FairyFestivalDefOf.FairyFestival_Work != null)
            {
                SetAnimationIfNeeded(FairyFestivalDefOf.FairyFestival_Work);
                return;
            }

            if (FairyFestivalDefOf.FairyFestival_Idle != null)
            {
                SetAnimationIfNeeded(FairyFestivalDefOf.FairyFestival_Idle);
            }
        }

        private void SetAnimationIfNeeded(AnimationDef animation)
        {
            if (animation != null && Drawer?.renderer != null && Drawer.renderer.CurAnimation != animation)
            {
                Drawer.renderer.SetAnimation(animation);
            }
        }
    }
}
