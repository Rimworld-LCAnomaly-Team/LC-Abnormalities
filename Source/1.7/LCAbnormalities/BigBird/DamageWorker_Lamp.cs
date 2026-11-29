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
    /// 目灯（WAW 黑伤重锤）伤害处理器：
    /// 重击目标并造成 2 格范围 55% 溅射黑伤，伴随原作 hammer 锤击音效与黑金冲击波 VFX；
    /// 命中时有 25% 概率施加“目灯凝视”（迟缓 + 侵蚀易伤，再次命中额外增伤 25% 并浮现大鸟金眸印记）。
    /// </summary>
    public class DamageWorker_Lamp : DamageWorker_FourColor
    {
        private const float VulnerabilityProcChance = 0.25f;

        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Map victimMap = victim?.MapHeld;
            IntVec3 center = victim?.PositionHeld ?? IntVec3.Invalid;
            Vector3 hitPos = victim != null
                ? (victim.Spawned ? victim.DrawPos : center.ToVector3Shifted())
                : Vector3.zero;

            Pawn vp = victim as Pawn;
            bool alreadyMarked = vp != null && !vp.Dead && !vp.Destroyed && BigBirdDefOf.LC_LampDazed != null
                && (vp.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_LampDazed) ?? false);

            // 侵蚀易伤：对已被目灯凝视标记的目标造成 +25% 额外黑伤
            if (alreadyMarked)
            {
                dinfo.SetAmount(dinfo.Amount * 1.25f);
            }

            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);

            bool proc = false;
            if (vp != null && !vp.Dead && !vp.Destroyed && BigBirdDefOf.LC_LampDazed != null)
            {
                if (alreadyMarked || Rand.Chance(VulnerabilityProcChance))
                {
                    LCAbnormalitiesHelper.ApplyOrRefreshHediff(vp, BigBirdDefOf.LC_LampDazed, 1f);
                    proc = true;
                }
            }

            if (victim != null && victimMap != null && center.InBounds(victimMap))
            {
                Map map = victimMap;

                // Play authentic Lobotomy Corp hammer.wav + spawn custom GLSL golden-black smash impact VFX!
                if (BigBirdDefOf.LC_Lamp_Hammer != null)
                {
                    BigBirdDefOf.LC_Lamp_Hammer.PlayOneShot(new TargetInfo(center, map));
                }
                BigBirdVfxUtility.SpawnLampImpact(map, hitPos, radius: 2.2f, proc: proc);
                if (proc && vp != null && vp.Spawned)
                {
                    BigBirdVfxUtility.SpawnLampEyeMark(vp, duration: 75);
                }

                if (dinfo.Instigator is Pawn attacker)
                {
                    if (!EgoWeaponAnimationManager.IsPlaying(attacker, LampWeaponAnimHandler.ClipSkillSlam)
                        && !EgoWeaponAnimationManager.IsPlaying(attacker, LampWeaponAnimHandler.ClipSkillWarmup))
                    {
                        ThingWithComps heldWeapon = attacker.equipment?.Primary;
                        if (heldWeapon != null && heldWeapon.def?.defName == LampWeaponAnimHandler.WeaponDefName)
                        {
                            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, hitPos);
                            EgoWeaponAnimationManager.Play(attacker, heldWeapon, LampWeaponAnimHandler.ClipNormalSmash, 64, aimAngle);
                        }
                    }

                    float splashAmt = Mathf.Max(5f, dinfo.Amount * 0.55f);
                    List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                    for (int i = 0; i < nearby.Count; i++)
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

                        if (other.Position.DistanceTo(center) <= 2.1f)
                        {
                            bool otherMarked = BigBirdDefOf.LC_LampDazed != null
                                && (other.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_LampDazed) ?? false);
                            float finalSplash = otherMarked ? splashAmt * 1.25f : splashAmt;

                            other.TakeDamage(new DamageInfo(
                                LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage,
                                finalSplash,
                                0.35f,
                                dinfo.Angle,
                                attacker,
                                weapon: dinfo.Weapon));
                            if (!other.Dead && BigBirdDefOf.LC_LampDazed != null && (otherMarked || Rand.Chance(VulnerabilityProcChance)))
                            {
                                LCAbnormalitiesHelper.ApplyOrRefreshHediff(other, BigBirdDefOf.LC_LampDazed, 0.8f);
                                BigBirdVfxUtility.SpawnLampEyeMark(other, duration: 60);
                            }
                        }
                    }
                }
            }

            return result;
        }
    }
}
