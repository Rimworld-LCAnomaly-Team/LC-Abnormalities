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
    /// 振翅（Wingbeat）E.G.O. 武器专属伤害处理器：
    /// 1) 还原脑叶公司原作双段交替近战挥击（左右交替的荧光精灵羽翼红伤弧斩特效）；
    /// 2) 命中血肉目标时为挥舞者吸收 15% 造成的伤害，并生成猩红→翡翠吸血丝带与疗愈光环特效。
    /// </summary>
    public class DamageWorker_WingbeatLifesteal : LCAnomalyCore.DamageWorker.DamageWorker_FourColor
    {
        private static readonly Dictionary<int, int> SwingParityByAttacker = new Dictionary<int, int>();

        public override Verse.DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Verse.DamageWorker.DamageResult result = base.Apply(dinfo, victim);

            Map map = victim?.MapHeld ?? dinfo.Instigator?.MapHeld;
            if (map != null && victim != null)
            {
                Vector3 victimVec = victim.Spawned
                    ? victim.DrawPos.Yto0()
                    : victim.PositionHeld.ToVector3Shifted().Yto0();
                Vector3 attackerVec = dinfo.Instigator != null && dinfo.Instigator.Spawned
                    ? dinfo.Instigator.DrawPos.Yto0()
                    : victimVec + Vector3.left;
                Vector3 dir = (victimVec - attackerVec).Yto0();
                float yaw = dir.sqrMagnitude > 0.001f
                    ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg
                    : dinfo.Angle;

                bool flipSweep = false;
                if (dinfo.Instigator != null)
                {
                    int id = dinfo.Instigator.thingIDNumber;
                    SwingParityByAttacker.TryGetValue(id, out int count);
                    flipSweep = (count % 2) == 1;
                    SwingParityByAttacker[id] = count + 1;
                    if (SwingParityByAttacker.Count > 128)
                    {
                        SwingParityByAttacker.Clear();
                    }
                }

                // Alternating Wingbeat gossamer-crimson slash VFX (2-step sequential strike feel)
                FairyFestivalVfxUtility.SpawnWingbeatSlash(
                    map,
                    victimVec,
                    yaw,
                    scale: 1.65f,
                    flipSweep: flipSweep,
                    crimsonFeastMode: false,
                    durationTicks: 16);

                if (result.totalDamageDealt > 0f
                    && dinfo.Instigator is Pawn attacker
                    && !attacker.Dead
                    && victim is Pawn targetPawn
                    && targetPawn.RaceProps?.IsFlesh == true)
                {
                    float heal = Mathf.Min(6f, result.totalDamageDealt * 0.15f);
                    LCAbnormalitiesHelper.HealInjuries(attacker, heal);
                    FairyFestivalVfxUtility.SpawnWingbeatLifesteal(map, victimVec, attacker);
                }
            }

            return result;
        }
    }
}
