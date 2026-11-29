using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 赤红疤痕 E.G.O. 武器与小红帽通用猩红霰弹投射物：
    /// 飞行沿途抛洒炽热红金火星，命中时引爆猩红冲击波与灼热火星特效（低血狂暴时附带猩红斩裂光弧）。
    /// </summary>
    public class Projectile_CrimsonScarShot : Bullet
    {
        internal static bool IsApplyingImpact;

        private int flightTicks;

        protected override void TickInterval(int delta)
        {
            base.TickInterval(delta);
            if (!Spawned || Map == null)
            {
                return;
            }

            flightTicks += delta;
            if (flightTicks % 2 == 0)
            {
                FleckMaker.ThrowMicroSparks(ExactPosition, Map);
            }
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            Vector3 impactPos = hitThing != null && hitThing.Spawned ? hitThing.DrawPos.Yto0() : ExactPosition.Yto0();
            Vector3 shotDir = (destination - origin).Yto0();
            bool berserk = launcher is Pawn lp && !lp.Dead && lp.health?.summaryHealth != null && lp.health.summaryHealth.SummaryHealthPercent < 0.55f;

            IsApplyingImpact = true;
            try
            {
                base.Impact(hitThing, blockedByShield);
            }
            finally
            {
                IsApplyingImpact = false;
            }

            if (map != null)
            {
                LittleRedVfxUtility.SpawnImpactBurst(map, impactPos, berserk ? 1.45f : 1.05f, berserk);
                if (berserk && hitThing != null)
                {
                    float yaw = LittleRedVfxUtility.VectorToYawDeg(shotDir);
                    LittleRedVfxUtility.SpawnSlash(map, impactPos, yaw + Rand.Range(-30f, 30f), 1.65f, flipSweep: Rand.Bool, berserk: true, lifeTicks: 14, spanRad: 2.65f);
                }
            }
        }
    }
}
