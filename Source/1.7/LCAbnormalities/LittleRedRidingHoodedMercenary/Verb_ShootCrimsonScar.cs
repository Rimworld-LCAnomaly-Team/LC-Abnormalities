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
    /// 赤红疤痕 E.G.O. 武器专用射击动词：
    /// 每次击发均在枪口绽放自定义 GLSL 猩红霰弹爆焰锥与散射曳光弹线，并在持握者半血以下触发猩红狂暴强化光效。
    /// </summary>
    public class Verb_ShootCrimsonScar : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && Caster != null && Caster.MapHeld != null)
            {
                Vector3 origin = Caster.DrawPos.Yto0();
                Vector3 targetPos = currentTarget.IsValid ? currentTarget.CenterVector3.Yto0() : (origin + Vector3.right);
                Vector3 dir = (targetPos - origin).Yto0();
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = Vector3.right;
                }
                dir.Normalize();

                bool berserk = Caster is Pawn p && !p.Dead && p.health?.summaryHealth != null && p.health.summaryHealth.SummaryHealthPercent < 0.55f;
                if (Caster is Pawn shooter && !EgoWeaponAnimationManager.IsPlaying(shooter, "CrimsonScar_Skill"))
                {
                    float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(shooter, targetPos);
                    EgoWeaponAnimationManager.Play(
                        shooter,
                        EquipmentSource as ThingWithComps ?? shooter.equipment?.Primary,
                        CrimsonScarWeaponAnimHandler.ClipRangeShot,
                        34,
                        aimAngle);
                }

                Vector3 muzzlePos = origin + dir * 0.55f;
                LittleRedVfxUtility.SpawnShotgunCone(
                    Caster.MapHeld,
                    muzzlePos,
                    dir,
                    length: berserk ? 4.8f : 3.6f,
                    width: berserk ? 2.35f : 1.75f,
                    spread: berserk ? 0.65f : 0.52f,
                    berserk: berserk,
                    lifeTicks: berserk ? 16 : 13);

                FleckMaker.ThrowSmoke(muzzlePos, Caster.MapHeld, berserk ? 1.1f : 0.85f);
            }

            return fired;
        }
    }
}
