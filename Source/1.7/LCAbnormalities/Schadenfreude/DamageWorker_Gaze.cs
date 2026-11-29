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
    /// 凝视（HE 级猩红锯盘长柄武器）专属伤害处理器：
    /// 播放原作锯切音效（DontWatch / DontWatch_loop），触发旋转锯盘与 4 连黑铁猩红锯齿斩击 VFX，
    /// 叠加“凝视撕裂”破甲状态并附带额外锯齿撕扯红伤（当持握者处于镜头注视范围内时，追加锁孔注视增益）。
    /// </summary>
    public class DamageWorker_Gaze : DamageWorker_FourColor
    {
        public static bool IsInstigatorWatched(Thing instigator)
        {
            if (instigator == null || instigator.MapHeld == null || Find.CameraDriver == null || !instigator.PositionHeld.IsValid)
            {
                return false;
            }

            if (WorldRendererUtility.WorldSelected || Find.CurrentMap != instigator.MapHeld)
            {
                return false;
            }

            return Find.CameraDriver.CurrentViewRect.ExpandedBy(1).Contains(instigator.PositionHeld);
        }

        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Map victimMap = victim?.MapHeld;
            IntVec3 center = victim?.PositionHeld ?? IntVec3.Invalid;
            Vector3 hitPos = victim != null
                ? (victim.Spawned ? victim.DrawPos : center.ToVector3Shifted())
                : Vector3.zero;
            Vector3 instigatorPos = dinfo.Instigator != null && dinfo.Instigator.Spawned ? dinfo.Instigator.DrawPos : hitPos;

            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Gaze_Saw, victim);
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);

            if (victim == null)
            {
                return result;
            }

            bool watchedBoost = IsInstigatorWatched(dinfo.Instigator);

            if (victimMap != null && center.InBounds(victimMap))
            {
                float attackYaw = dinfo.Instigator != null && dinfo.Instigator.Spawned
                    ? (hitPos - instigatorPos).AngleFlat()
                    : dinfo.Angle;

                if (SchadenfreudeDefOf.LC_Gaze_SawLoop != null)
                {
                    LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Gaze_SawLoop, victim);
                }

                // Spawn authentic Gaze spinning bloody saw disc + 4 staggered serrated crimson slashes!
                SchadenfreudeVfxUtility.SpawnGazeFlurry(victimMap, hitPos, attackYaw, watchedBoost);

                if (dinfo.Instigator is Pawn attacker)
                {
                    if (!EgoWeaponAnimationManager.IsPlaying(attacker, GazeWeaponAnimHandler.ClipSkillWarmup)
                        && !EgoWeaponAnimationManager.IsPlaying(attacker, GazeWeaponAnimHandler.ClipSkillStorm))
                    {
                        ThingWithComps heldWeapon = attacker.equipment?.Primary;
                        if (heldWeapon != null && heldWeapon.def?.defName == GazeWeaponAnimHandler.WeaponDefName)
                        {
                            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, hitPos);
                            EgoWeaponAnimationManager.Play(attacker, heldWeapon, GazeWeaponAnimHandler.ClipNormalGrind, 58, aimAngle);
                        }
                    }
                }
            }

            if (victim is Pawn victimPawn && !victimPawn.Dead && !victimPawn.Destroyed && victimPawn.health?.hediffSet != null)
            {
                float newSeverity = 0.25f;
                if (SchadenfreudeDefOf.LC_GazeRending != null)
                {
                    Hediff existing = victimPawn.health.hediffSet.GetFirstHediffOfDef(SchadenfreudeDefOf.LC_GazeRending);
                    if (existing != null)
                    {
                        existing.Severity = Mathf.Min(1f, existing.Severity + 0.25f);
                        newSeverity = existing.Severity;
                    }
                    else
                    {
                        LCAbnormalitiesHelper.ApplyOrRefreshHediff(victimPawn, SchadenfreudeDefOf.LC_GazeRending, 0.25f);
                        newSeverity = 0.25f;
                    }
                }

                // Trigger crimson Keyhole Gaze flash when Gaze Rending reaches >= 50% stack or on watched boost
                if (victimMap != null && center.InBounds(victimMap) && (newSeverity >= 0.50f || watchedBoost))
                {
                    Vector3 vPos = victimPawn.Spawned ? victimPawn.DrawPos : center.ToVector3Shifted();
                    SchadenfreudeVfxUtility.SpawnKeyholePulse(victimMap, vPos, scale: 2.0f, lifeTicks: 20, withEyeMedallion: newSeverity >= 0.50f);
                }

                // 旋转锯刃追加一段 25% 红伤撕扯（镜头注视下提升至 35%）
                float shredRatio = watchedBoost ? 0.35f : 0.25f;
                float extraShred = Mathf.Max(2f, dinfo.Amount * shredRatio);
                victimPawn.TakeDamage(new DamageInfo(
                    LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                    extraShred,
                    0.35f,
                    dinfo.Angle,
                    dinfo.Instigator,
                    weapon: dinfo.Weapon));
            }

            return result;
        }
    }
}
