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
    /// <summary>韦尔奇乐牌汽水异想体 Pawn：驱动待机、工作舞动、出罐欢呼与差结果双虾摆臂多部件动画状态机。</summary>
    public class LC_WellCheersPawn : LC_StandardEntityPawn
    {
        private int oneShotAnimEndTick = -1;
        private bool oneShotIsAbduct;
        private int lastWorkingTick = -999999;

        public CompWellCheers WellCheersComp => EntityComp as CompWellCheers;

        public bool OneShotPlaying => Find.TickManager != null && oneShotAnimEndTick > Find.TickManager.TicksGame;

        public bool IsDispensingNow => OneShotPlaying && !oneShotIsAbduct;

        public bool IsWorkingNow => Find.TickManager != null && (Find.TickManager.TicksGame - lastWorkingTick) <= 6;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref oneShotAnimEndTick, "wcOneShotAnimEndTick", -1);
            Scribe_Values.Look(ref oneShotIsAbduct, "wcOneShotIsAbduct", false);
        }

        protected override void Tick()
        {
            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }

        public override void TickHolded()
        {
            base.TickHolded();
            UpdateAnimation();
        }

        public void NotifyWorkingTick()
        {
            if (Find.TickManager != null)
            {
                lastWorkingTick = Find.TickManager.TicksGame;
            }

            if (!OneShotPlaying && WellCheersDefOf.WellCheers_Work != null)
            {
                SetAnimationIfNeeded(WellCheersDefOf.WellCheers_Work);
            }
        }

        public void PlayDispenseAnimation()
        {
            AnimationDef anim = WellCheersDefOf.WellCheers_Dispense;
            if (anim == null || Find.TickManager == null)
            {
                return;
            }

            oneShotIsAbduct = false;
            oneShotAnimEndTick = Find.TickManager.TicksGame + anim.durationTicks;
            SetAnimationIfNeeded(anim);
        }

        public void PlayAbductAnimation()
        {
            AnimationDef anim = WellCheersDefOf.WellCheers_Abduct;
            if (anim == null || Find.TickManager == null)
            {
                return;
            }

            oneShotIsAbduct = true;
            oneShotAnimEndTick = Find.TickManager.TicksGame + anim.durationTicks;
            SetAnimationIfNeeded(anim);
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
                    AnimationDef target = oneShotIsAbduct ? WellCheersDefOf.WellCheers_Abduct : WellCheersDefOf.WellCheers_Dispense;
                    if (target != null)
                    {
                        SetAnimationIfNeeded(target);
                    }
                    return;
                }

                oneShotAnimEndTick = -1;
                oneShotIsAbduct = false;
            }

            if (IsWorkingNow && WellCheersDefOf.WellCheers_Work != null)
            {
                SetAnimationIfNeeded(WellCheersDefOf.WellCheers_Work);
                return;
            }

            if (WellCheersDefOf.WellCheers_Idle != null)
            {
                SetAnimationIfNeeded(WellCheersDefOf.WellCheers_Idle);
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
