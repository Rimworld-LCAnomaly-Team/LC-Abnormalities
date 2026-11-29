using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>穿刺乐园长矛近战伤害工人：爆发猩红突刺光矛 VFX 并确保触发普攻前刺动画。</summary>
    public class DamageWorker_HeavenSpear : DamageWorker_FourColor
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Map victimMap = victim?.MapHeld;
            IntVec3 center = victim?.PositionHeld ?? IntVec3.Invalid;
            Vector3 hitPos = victim != null
                ? (victim.Spawned ? victim.DrawPos : center.ToVector3Shifted())
                : Vector3.zero;

            DamageResult result = base.Apply(dinfo, victim);

            if (victimMap != null && center.InBounds(victimMap))
            {
                Def.SoundDefOf.BurrowingHeaven_attack?.PlayOneShot(new TargetInfo(center, victimMap));

                Vector3 origin = dinfo.Instigator != null && dinfo.Instigator.Spawned
                    ? dinfo.Instigator.DrawPos.Yto0()
                    : hitPos.Yto0();
                Vector3 dir = (hitPos.Yto0() - origin).Yto0();
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = Vector3.right;
                }
                dir.Normalize();

                float yawDeg = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
                HeavenVfxUtility.SpawnSpearThrust(victimMap, origin + dir * 0.35f, yawDeg, lengthScale: 2.55f, widthScale: 1.05f, lifeTicks: 16);

                if (dinfo.Instigator is Pawn attacker)
                {
                    if (!EgoWeaponAnimationManager.IsPlaying(attacker, HeavenWeaponAnimHandler.ClipSkillWarmup)
                        && !EgoWeaponAnimationManager.IsPlaying(attacker, HeavenWeaponAnimHandler.ClipSkillSkewer))
                    {
                        ThingWithComps heldWeapon = attacker.equipment?.Primary;
                        if (heldWeapon != null && heldWeapon.def?.defName == HeavenWeaponAnimHandler.WeaponDefName)
                        {
                            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(attacker, hitPos);
                            EgoWeaponAnimationManager.Play(attacker, heldWeapon, HeavenWeaponAnimHandler.ClipNormalThrust, 54, aimAngle);
                        }
                    }
                }
            }

            return result;
        }
    }
}
