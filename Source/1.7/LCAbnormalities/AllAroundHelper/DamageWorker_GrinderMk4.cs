using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Buildings;
using LCAnomalyCore.Comp.Pawns;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>
    /// 粉碎机 Mk4（HE 级高频电锯长柄武器）伤害处理器：
    /// 每次命中播放原作锯切音效并触发旋转锯齿环 + 4 连锯齿撕裂刀光 VFX，对主目标施加 45% 额外红伤撕裂，
    /// 并顺势割伤主目标周围 1.65 格内最多 2 名敌对目标（40% 红伤溅射）。
    /// </summary>
    public class DamageWorker_GrinderMk4 : DamageWorker_FourColor
    {
        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);
            if (victim == null)
            {
                return result;
            }

            Map map = victim.MapHeld;
            IntVec3 center = victim.PositionHeld;
            if (map != null && center.InBounds(map))
            {
                Vector3 hitPos = victim.Spawned ? victim.DrawPos : center.ToVector3Shifted();
                float attackYaw = dinfo.Instigator != null && dinfo.Instigator.Spawned
                    ? (hitPos - dinfo.Instigator.DrawPos).AngleFlat()
                    : dinfo.Angle;

                // Play authentic Lobotomy Corp Grinder Mk4 buzzsaw audio + spawn spinning Helper_Edge sawblade flurry VFX!
                LCAbnormalitiesHelper.PlaySoundAt(AllAroundHelperDefOf.LC_GrinderMk4_Hit, victim);
                AllAroundHelperVfxUtility.SpawnGrinderFlurry(map, hitPos, attackYaw);

                // Extra rotary shredding hit on the primary target
                if (!victim.Destroyed && !(victim is Pawn vp && vp.Dead))
                {
                    float extraDmg = Mathf.Max(3f, dinfo.Amount * 0.45f);
                    DamageInfo shred = new DamageInfo(
                        LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                        extraDmg,
                        dinfo.ArmorPenetrationInt,
                        dinfo.Angle,
                        dinfo.Instigator,
                        weapon: dinfo.Weapon);
                    victim.TakeDamage(shred);
                }

                // Short-range rotary buzzsaw cleave against up to 2 adjacent hostile foes
                if (dinfo.Instigator is Pawn attacker)
                {
                    float cleaveDmg = Mathf.Max(4f, dinfo.Amount * 0.40f);
                    int cleaved = 0;
                    List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                    for (int i = 0; i < nearby.Count && cleaved < 2; i++)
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

                        if (other.Position.DistanceTo(center) <= 1.65f)
                        {
                            other.TakeDamage(new DamageInfo(
                                LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage,
                                cleaveDmg,
                                0.25f,
                                attackYaw,
                                attacker,
                                weapon: dinfo.Weapon));
                            AllAroundHelperVfxUtility.SpawnSawSlash(map, other.DrawPos, attackYaw + Rand.Range(-35f, 35f), scale: 1.55f, flipSweep: (cleaved % 2) == 1, lifeTicks: 12);
                            AllAroundHelperVfxUtility.SpawnSparkBurst(map, other.DrawPos, scale: 0.65f, lifeTicks: 11, isCrimson: true);
                            cleaved++;
                        }
                    }
                }
            }

            return result;
        }
    }
}
