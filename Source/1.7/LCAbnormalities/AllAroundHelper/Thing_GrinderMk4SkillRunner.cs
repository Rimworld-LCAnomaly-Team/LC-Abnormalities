using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>驱动「过载突切」多拍连锯与第 44 tick 终结重斩的纯逻辑实体。</summary>
    public class Thing_GrinderMk4SkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float shredRadius;
        private FloatRange pulseDmgRange;
        private FloatRange finaleDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private int pulseStep;
        private bool finaleExecuted;
        private bool initialized;

        private const int FinaleTick = 44;
        private const int TotalDurationTicks = 84;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange pulseDmg,
            FloatRange finaleDmg,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            shredRadius = Mathf.Max(1.8f, radius);
            pulseDmgRange = pulseDmg;
            finaleDmgRange = finaleDmg;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            pulseStep = 0;
            finaleExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != GrinderMk4WeaponAnimHandler.WeaponDefName)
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

            if ((ageTicks == 12 && pulseStep == 0) || (ageTicks == 24 && pulseStep == 1) || (ageTicks == 36 && pulseStep == 2))
            {
                pulseStep++;
                bool flip = (pulseStep % 2) == 1;
                AllAroundHelperVfxUtility.SpawnSawSlash(Map, anchorPos, yaw + (flip ? 28f : -28f), scale: 2.15f, flipSweep: flip, lifeTicks: 14, spanRad: 2.6f);
                AllAroundHelperVfxUtility.SpawnSparkBurst(Map, anchorPos, scale: 1.0f, lifeTicks: 12, isCrimson: true);
                IntVec3 cell = anchorPos.ToIntVec3().ClampInsideMap(Map);
                if (cell.InBounds(Map))
                {
                    AllAroundHelperDefOf.LC_GrinderMk4_Hit?.PlayOneShot(new TargetInfo(cell, Map));
                }
                CompAbilityEffect_GrinderMk4Rush.ApplySawBurst(Map, caster, primaryTarget, anchorPos, shredRadius, pulseDmgRange, armorPen, weaponDef, yaw);
            }

            if (!finaleExecuted && ageTicks >= FinaleTick)
            {
                finaleExecuted = true;
                IntVec3 cell = anchorPos.ToIntVec3().ClampInsideMap(Map);
                if (cell.InBounds(Map))
                {
                    AllAroundHelperDefOf.LC_AllAroundHelper_Transform?.PlayOneShot(new TargetInfo(cell, Map));
                }
                AllAroundHelperVfxUtility.SpawnGrinderFlurry(Map, anchorPos, yaw);
                AllAroundHelperVfxUtility.SpawnSparkBurst(Map, anchorPos, scale: 1.45f, lifeTicks: 16, isCrimson: true);
                CompAbilityEffect_GrinderMk4Rush.ApplySawBurst(Map, caster, primaryTarget, anchorPos, shredRadius + 0.4f, finaleDmgRange, armorPen + 0.06f, weaponDef, yaw, stunTicks: 45);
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
