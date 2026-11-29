using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Interface;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 赤红疤痕（WAW 红伤武器）专属伤害处理器：
    /// 持握者血量越低伤害越高（最高 +50%）；近战弯镰挥砍触发专属 GLSL 猩红黑核月牙斩击特效与原版斩击音效，
    /// 半血以下狂暴状态触发强化双弧猩红斩并顺劈身旁 1 名敌对目标。
    /// </summary>
    public class DamageWorker_CrimsonScar : DamageWorker_FourColor
    {
        private static bool inCrimsonCleavePass;

        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            if (inCrimsonCleavePass)
            {
                return base.Apply(dinfo, victim);
            }

            bool berserk = false;
            if (dinfo.Instigator is Pawn attacker && !attacker.Dead && attacker.health?.summaryHealth != null)
            {
                float hpPct = attacker.health.summaryHealth.SummaryHealthPercent;
                berserk = hpPct < 0.55f;
                float missingFraction = Mathf.Clamp01(1f - hpPct);
                float bonusMult = 1f + Mathf.Clamp01(missingFraction / 0.6f) * 0.50f;
                if (bonusMult > 1.001f)
                {
                    dinfo.SetAmount(dinfo.Amount * bonusMult);
                }
            }

            Map victimMap = victim?.MapHeld;
            IntVec3 victimCell = victim?.PositionHeld ?? IntVec3.Invalid;
            Vector3 vicPos = victim != null
                ? (victim.Spawned ? victim.DrawPos.Yto0() : victimCell.ToVector3Shifted().Yto0())
                : Vector3.zero;

            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);

            // Detect melee crimson sickle strikes (non-projectile weapon strikes from Crimson Scar), including lethal strikes
            if (!Projectile_CrimsonScarShot.IsApplyingImpact &&
                dinfo.Instigator is Pawn meleeAttacker && victim != null && victimMap != null && victimCell.InBounds(victimMap) &&
                dinfo.Weapon != null &&
                dinfo.Weapon.defName == CrimsonScarWeaponAnimHandler.WeaponDefName &&
                meleeAttacker.Spawned)
            {
                {
                    Map map = victimMap;
                    Vector3 attPos = meleeAttacker.DrawPos.Yto0();
                    Vector3 dir = (vicPos - attPos).Yto0();
                    float yaw = dir.sqrMagnitude > 0.001f ? LittleRedVfxUtility.VectorToYawDeg(dir) : dinfo.Angle;

                    if (!EgoWeaponAnimationManager.IsPlaying(meleeAttacker, "CrimsonScar_Skill"))
                    {
                        ThingWithComps heldWeapon = meleeAttacker.equipment?.Primary;
                        if (heldWeapon != null && heldWeapon.def?.defName == CrimsonScarWeaponAnimHandler.WeaponDefName)
                        {
                            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(meleeAttacker, vicPos);
                            EgoWeaponAnimationManager.Play(
                                meleeAttacker,
                                heldWeapon,
                                CrimsonScarWeaponAnimHandler.ClipMeleeSlash,
                                48,
                                aimAngle,
                                variant: berserk ? 1 : 0);
                        }
                    }

                    SoundDef sfx = berserk
                        ? LittleRedDefOf.LC_LittleRed_AtkPower
                        : (Rand.Bool ? LittleRedDefOf.LC_LittleRed_Atk1 : LittleRedDefOf.LC_LittleRed_Atk2);
                    if (sfx != null)
                    {
                        Verse.Sound.SoundStarter.PlayOneShot(sfx, new TargetInfo(victimCell, map));
                    }

                    LittleRedVfxUtility.SpawnSlash(
                        map,
                        Vector3.Lerp(attPos, vicPos, 0.62f),
                        yaw,
                        scale: berserk ? 2.35f : 1.85f,
                        flipSweep: Rand.Bool,
                        berserk: berserk,
                        lifeTicks: berserk ? 16 : 13,
                        spanRad: berserk ? 2.85f : 2.45f);

                    LittleRedVfxUtility.SpawnImpactBurst(map, vicPos, berserk ? 1.30f : 0.95f, berserk);

                    if (berserk)
                    {
                        // Berserk overdrive: second cross-slash + cleave 1 adjacent hostile (faithful to Lobotomy Corp <50% HP berserk!)
                        LittleRedVfxUtility.SpawnSlash(
                            map,
                            vicPos,
                            yaw + 32f,
                            scale: 2.05f,
                            flipSweep: true,
                            berserk: true,
                            lifeTicks: 14,
                            spanRad: 2.65f);

                        List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                        inCrimsonCleavePass = true;
                        try
                        {
                            for (int i = 0; i < nearby.Count; i++)
                            {
                                Pawn other = nearby[i];
                                if (other == null || other == victim || other == meleeAttacker || other.Dead || other.Destroyed || !other.Spawned)
                                {
                                    continue;
                                }

                                if (!other.HostileTo(meleeAttacker))
                                {
                                    continue;
                                }

                                if (other.Position.DistanceTo(victimCell) <= 2.3f)
                                {
                                    other.TakeDamage(new DamageInfo(
                                        LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                                        Mathf.Max(3f, dinfo.Amount * 0.65f),
                                        0.45f,
                                        dinfo.Angle,
                                        meleeAttacker,
                                        weapon: dinfo.Weapon));
                                    LittleRedVfxUtility.SpawnImpactBurst(map, other.DrawPos.Yto0(), 1.0f, berserk: true);
                                    break;
                                }
                            }
                        }
                        finally
                        {
                            inCrimsonCleavePass = false;
                        }
                    }
                }
            }

            return result;
        }
    }
}
