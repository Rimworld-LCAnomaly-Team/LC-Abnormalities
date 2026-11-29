using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>驱动「窥孔锯暴」多拍锯齿连击与第 48 tick 终结斩的纯逻辑实体。</summary>
    public class Thing_GazeSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float slashRadius;
        private FloatRange tickDmgRange;
        private FloatRange finisherDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int flurryStep;
        private bool finisherExecuted;
        private bool initialized;

        private const int FinisherTick = 48;
        private const int TotalDurationTicks = 92;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange tickDamage,
            FloatRange finisherDamage,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            slashRadius = Mathf.Max(1.8f, radius);
            tickDmgRange = tickDamage;
            finisherDmgRange = finisherDamage;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            flurryStep = 0;
            finisherExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != GazeWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                anchorPos = primaryTarget.DrawPos.Yto0();
                EgoWeaponAnimationManager.UpdateAimAngle(caster, EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos));
            }

            Vector3 dir = (anchorPos - caster.DrawPos.Yto0()).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();
            float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
            DamageDef skillDmg = SchadenfreudeDefOf.LC_Gaze_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;

            if ((ageTicks == 12 && flurryStep == 0) || (ageTicks == 24 && flurryStep == 1) || (ageTicks == 36 && flurryStep == 2))
            {
                flurryStep++;
                bool flip = (flurryStep % 2) == 1;
                SchadenfreudeVfxUtility.SpawnGazeSlash(Map, Vector3.Lerp(caster.DrawPos.Yto0(), anchorPos, 0.72f), yaw + (flip ? 24f : -24f), scale: 2.25f, flipSweep: flip, lifeTicks: 14, spanRad: 2.35f);
                SchadenfreudeVfxUtility.SpawnBloodBurst(Map, anchorPos, yaw, scale: 1.65f, lifeTicks: 16);
                if (SchadenfreudeDefOf.LC_Gaze_SawLoop != null)
                {
                    SchadenfreudeDefOf.LC_Gaze_SawLoop.PlayOneShot(new TargetInfo(anchorPos.ToIntVec3().ClampInsideMap(Map), Map));
                }
                CompAbilityEffect_GazeSawstorm.ApplySawSlice(Map, caster, primaryTarget, anchorPos, slashRadius, tickDmgRange, armorPen, skillDmg, weaponDef, yaw);
            }

            if (!finisherExecuted && ageTicks >= FinisherTick)
            {
                finisherExecuted = true;
                IntVec3 cell = anchorPos.ToIntVec3().ClampInsideMap(Map);
                if (cell.InBounds(Map))
                {
                    SchadenfreudeDefOf.LC_Schadenfreude_SkillEnd?.PlayOneShot(new TargetInfo(cell, Map));
                }
                SchadenfreudeVfxUtility.SpawnGazeFlurry(Map, anchorPos, yaw, watchedBoost: true);
                SchadenfreudeVfxUtility.SpawnKeyholePulse(Map, anchorPos, scale: 3.6f, lifeTicks: 30, withEyeMedallion: true);
                bool watched = DamageWorker_Gaze.IsInstigatorWatched(caster);
                CompAbilityEffect_GazeSawstorm.ApplySawSlice(Map, caster, primaryTarget, anchorPos, slashRadius + 0.4f, finisherDmgRange, armorPen, skillDmg, weaponDef, yaw, bonusMultiplier: watched ? 1.25f : 1.0f, stunTicks: 50);
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
