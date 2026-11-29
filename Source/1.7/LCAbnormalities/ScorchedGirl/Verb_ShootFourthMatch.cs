using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>「第四根火柴之焰」普通射击动词：开火时触发后坐与膛口烈焰。</summary>
    public class Verb_ShootFourthMatch : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && CasterPawn != null && CasterPawn.Spawned && CasterPawn.MapHeld != null)
            {
                Vector3 cPos = CasterPawn.DrawPos.Yto0();
                Vector3 targetPos = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (cPos + Vector3.right);
                Vector3 dir = (targetPos - cPos).Yto0();
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = Vector3.right;
                }
                dir.Normalize();

                if (!EgoWeaponAnimationManager.IsPlaying(CasterPawn, FourthMatchWeaponAnimHandler.ClipSkillWarmup)
                    && !EgoWeaponAnimationManager.IsPlaying(CasterPawn, FourthMatchWeaponAnimHandler.ClipSkillIgnition))
                {
                    float aim = EgoWeaponAnimationUtility.ResolveAimAngle(CasterPawn, targetPos);
                    EgoWeaponAnimationManager.Play(CasterPawn, CasterPawn.equipment?.Primary, FourthMatchWeaponAnimHandler.ClipRangeShot, 28, aim);
                }

                ScorchedGirlVfx.SpawnMuzzleBlast(cPos + dir * 0.65f, dir, CasterPawn.MapHeld);
            }

            return fired;
        }
    }
}
