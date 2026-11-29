using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>喙 E.G.O. 武器普通射击动词：开火瞬间触发手枪上跳后坐力动作与枪口啄击火花。</summary>
    public class Verb_ShootBeak : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && Caster is Pawn casterPawn && casterPawn.equipment?.Primary is ThingWithComps weapon &&
                weapon.def?.defName == BeakWeaponAnimHandler.WeaponDefName)
            {
                Vector3 targetPos = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (casterPawn.DrawPos.Yto0() + Vector3.right);

                if (!EgoWeaponAnimationManager.IsPlaying(casterPawn, BeakWeaponAnimHandler.ClipSkillWarmup)
                    && !EgoWeaponAnimationManager.IsPlaying(casterPawn, BeakWeaponAnimHandler.ClipSkillBarrage))
                {
                    float aim = EgoWeaponAnimationUtility.ResolveAimAngle(casterPawn, targetPos);
                    EgoWeaponAnimationManager.Play(casterPawn, weapon, BeakWeaponAnimHandler.ClipRangeShot, 22, aim);
                }

                Map map = casterPawn.MapHeld;
                if (map != null)
                {
                    Vector3 casterPos = casterPawn.DrawPos.Yto0();
                    Vector3 dir = (targetPos - casterPos).Yto0();
                    if (dir.sqrMagnitude < 0.001f)
                    {
                        dir = Vector3.right;
                    }
                    dir.Normalize();
                    BeakVfxUtility.SpawnPeckBurst(map, casterPos + dir * 0.56f, scale: 0.78f, lifeTicks: 8);
                }
            }

            return fired;
        }
    }
}
