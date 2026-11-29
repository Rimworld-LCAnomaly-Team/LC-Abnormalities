using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 正义裁决者（ALEPH 蓝伤长刃）专属伤害处理器：
    /// 还原脑叶公司 60% 常规苍白连斩（5 段刃光）与 40% 扩展天平裁决连击（黄金天平印记 + 8 段裁决刃光 + 增伤顺劈），
    /// 播放原版 judgement2_1~4 音效并顺劈周围敌对目标。
    /// </summary>
    public class DamageWorker_Justitia : DamageWorker_FourColor
    {
        private const float ExtendedComboChance = 0.40f;
        private static bool inJustitiaCleavePass;

        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            if (inJustitiaCleavePass)
            {
                return base.Apply(dinfo, victim);
            }

            bool isExtendedCombo = Rand.Chance(ExtendedComboChance);
            if (isExtendedCombo)
            {
                // Extended 10-hit judgement verdict pattern delivers an enhanced Pale strike
                dinfo.SetAmount(dinfo.Amount * 1.35f);
            }

            Map victimMap = victim?.MapHeld;
            IntVec3 center = victim?.PositionHeld ?? IntVec3.Invalid;
            Vector3 victimVec = victim != null
                ? (victim.Spawned ? victim.DrawPos.Yto0() : center.ToVector3Shifted().Yto0())
                : Vector3.zero;

            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);

            if (dinfo.Instigator is Pawn attacker && victim != null && victimMap != null && center.InBounds(victimMap))
            {
                Map map = victimMap;
                Vector3 attackerVec = attacker.Spawned ? attacker.DrawPos.Yto0() : victimVec + Vector3.left;
                Vector3 attackDir = (victimVec - attackerVec).Yto0();
                float attackYaw = attackDir.sqrMagnitude > 0.001f
                    ? Mathf.Atan2(-attackDir.z, attackDir.x) * Mathf.Rad2Deg
                    : dinfo.Angle;

                // Trigger vertical overhead slash animation on Justitia wielder when not in Verdict Charge / Flurry
                if (!EgoWeaponAnimationManager.IsPlaying(attacker, JustitiaWeaponAnimHandler.ClipVerdictFlurry)
                    && !EgoWeaponAnimationManager.IsPlaying(attacker, JustitiaWeaponAnimHandler.ClipVerdictCharge))
                {
                    ThingWithComps heldWeapon = attacker.equipment?.Primary;
                    if (heldWeapon != null && heldWeapon.def?.defName == JustitiaWeaponAnimHandler.WeaponDefName)
                    {
                        float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, victimVec);
                        EgoWeaponAnimationManager.Play(attacker, heldWeapon, JustitiaWeaponAnimHandler.ClipNormalSlash, 62, aimAngle);
                    }
                }

                // Spawn authentic multi-slash Pale crescent combo VFX & SFX (60% standard / 40% extended golden scale verdict)
                JudgementBirdVfxUtility.SpawnJustitiaCombo(map, victimVec, attackYaw, isExtendedCombo);

                int maxCleaveTargets = isExtendedCombo ? 3 : 2;
                float cleaveRadius = isExtendedCombo ? 2.6f : 2.2f;
                float cleavePoints = Mathf.Max(2f, dinfo.Amount * (isExtendedCombo ? 0.65f : 0.60f));
                int cleaved = 0;

                List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                inJustitiaCleavePass = true;
                try
                {
                    for (int i = 0; i < nearby.Count && cleaved < maxCleaveTargets; i++)
                    {
                        Pawn other = nearby[i];
                        if (other == null || other == victim || other == attacker || other.Dead || other.Destroyed || !other.Spawned)
                        {
                            continue;
                        }

                        if (!other.HostileTo(attacker))
                        {
                            continue;
                        }

                        if (other.Position.DistanceTo(center) <= cleaveRadius)
                        {
                            Vector3 otherVec = other.DrawPos.Yto0();
                            JudgementBirdVfxUtility.SpawnPaleSlash(
                                map,
                                otherVec,
                                attackYaw + Rand.Range(-55f, 55f),
                                isExtendedCombo ? 1.75f : 1.45f,
                                flipSweep: (cleaved % 2) == 1,
                                isGoldenVerdict: isExtendedCombo,
                                lifeTicks: 15);

                            other.TakeDamage(new DamageInfo(
                                LCAnomalyCore.Defs.DamageDefOf.LC_PaleDamage,
                                cleavePoints,
                                1f,
                                dinfo.Angle,
                                attacker,
                                weapon: dinfo.Weapon));
                            cleaved++;
                        }
                    }
                }
                finally
                {
                    inJustitiaCleavePass = false;
                }
            }

            return result;
        }
    }
}
