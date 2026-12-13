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
    /// <summary>幸灾乐祸实体 Pawn：驱动全套解包 Spine 多部件骨骼动画、形态切换及动态四色抗性切换。</summary>
    public class LC_SchadenfreudePawn : LC_StandardEntityPawn, ILCFourColorDynamicResistance, ILCMeleeAnimation
    {
        public CompSchadenfreude SchadenComp => EntityComp as CompSchadenfreude;

        public bool IsHeldOnPlatform => IsHeldInContainment;

        public override string CurrentBodyTexPath => SchadenComp != null && SchadenComp.IsWatchedActive
            ? "Things/Pawn/Schadenfreude/Schadenfreude_Active"
            : "Things/Pawn/Schadenfreude/Schadenfreude";

        public override Vector2 CurrentBodyDrawSize => SchadenComp != null && SchadenComp.IsWatchedActive
            ? new Vector2(3.35f, 3.35f)
            : new Vector2(3.20f, 3.20f);

        public void PlayTransformAnimation()
        {
            if (SchadenfreudeDefOf.Schadenfreude_Transform != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(SchadenfreudeDefOf.Schadenfreude_Transform);
            }
        }

        public void PlayDrillAttackAnimation()
        {
            if (SchadenfreudeDefOf.Schadenfreude_DrillAttack != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(SchadenfreudeDefOf.Schadenfreude_DrillAttack);
            }
        }

        public void PlaySawWindupAnimation()
        {
            if (SchadenfreudeDefOf.Schadenfreude_SawWindup != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(SchadenfreudeDefOf.Schadenfreude_SawWindup);
            }
        }

        public void PlaySawSpinAnimation()
        {
            if (SchadenfreudeDefOf.Schadenfreude_SawSpin != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(SchadenfreudeDefOf.Schadenfreude_SawSpin);
            }
        }

        public void PlaySawRetractAnimation()
        {
            if (SchadenfreudeDefOf.Schadenfreude_SawRetract != null && Drawer?.renderer != null)
            {
                Drawer.renderer.SetAnimation(SchadenfreudeDefOf.Schadenfreude_SawRetract);
            }
        }

        public bool TryPlayMeleeAnimation(Thing target)
        {
            if (IsHeldOnPlatform || LCComp?.Escaped != true || !SchadenComp.IsWatchedActive) return false;
            if (SchadenComp.IsTransforming || SchadenComp.IsSawAttacking || SchadenComp.IsSawRetracting || SchadenComp.IsDrillAttacking) return true;
            return TryPlayMeleePose(SchadenfreudeDefOf.Schadenfreude_DrillAttack);
        }

        public void UpdateAnimation(bool force = false)
        {
            if (Drawer?.renderer == null)
            {
                return;
            }

            CompSchadenfreude comp = SchadenComp;
            AnimationDef desired;

            if (IsHeldOnPlatform || (comp != null && !comp.Escaped))
            {
                desired = (comp != null && comp.IsWatchedDuringStudy)
                    ? SchadenfreudeDefOf.Schadenfreude_Box_WorkWatched
                    : SchadenfreudeDefOf.Schadenfreude_Box_Idle;
            }
            else if (comp == null || !comp.IsWatchedActive)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_Box_Idle;
            }
            else if (comp.IsTransforming)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_Transform;
            }
            else if (comp.IsSawSpinning)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_SawSpin;
            }
            else if (comp.IsSawWindingUp)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_SawWindup;
            }
            else if (comp.IsSawRetracting)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_SawRetract;
            }
            else if (comp.IsDrillAttacking)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_DrillAttack;
            }
            else if (IsPlayingMeleePose)
            {
                return;
            }
            else if (pather != null && pather.Moving)
            {
                desired = SchadenfreudeDefOf.Schadenfreude_Walk;
            }
            else
            {
                desired = SchadenfreudeDefOf.Schadenfreude_Active_Idle;
            }

            if (desired != null && (force || Drawer.renderer.CurAnimation != desired))
            {
                Drawer.renderer.SetAnimation(desired);
            }
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            UpdateAnimation(force: true);
        }

        public override void TickHolded()
        {
            base.TickHolded();
            UpdateAnimation();
        }

        protected override void Tick()
        {
            CompSchadenfreude comp = SchadenComp;
            if (comp != null && (!comp.IsWatchedActive || comp.IsActionLocked) && pather?.Moving == true)
            {
                pather.StopDead();
            }

            base.Tick();
            if (!Destroyed)
            {
                UpdateAnimation();
            }
        }

        public bool TryGetDynamicFourColorResistance(FourColorDamageType damageType, out float resistance)
        {
            bool watched = SchadenComp != null && SchadenComp.IsWatchedActive;
            switch (damageType)
            {
                case FourColorDamageType.Red:
                    resistance = watched ? 1.2f : 0.6f;
                    return true;
                case FourColorDamageType.White:
                    resistance = watched ? 0.5f : 0.2f;
                    return true;
                case FourColorDamageType.Black:
                    resistance = watched ? 1.0f : 0.5f;
                    return true;
                case FourColorDamageType.Pale:
                    resistance = watched ? 1.5f : 0.7f;
                    return true;
                default:
                    resistance = 1.0f;
                    return false;
            }
        }
    }
}
