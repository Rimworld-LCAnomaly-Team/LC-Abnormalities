using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WellCheers
{
    /// <summary>苏打 E.G.O. 武器射击动词：在枪口喷发葡萄紫/樱桃红碳酸雾锥与飘散苏打气泡。</summary>
    public class Verb_ShootWellCheersEgo : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && Caster != null && Caster.Spawned && Caster.MapHeld != null)
            {
                Vector3 origin = Caster.DrawPos.Yto0();
                Vector3 targetPos = currentTarget.IsValid ? currentTarget.CenterVector3.Yto0() : (origin + Vector3.right);
                if (Caster is Pawn shooterPawn &&
                    !EgoWeaponAnimationManager.IsPlaying(shooterPawn, SodaWeaponAnimHandler.ClipSkillWarmup) &&
                    !EgoWeaponAnimationManager.IsPlaying(shooterPawn, SodaWeaponAnimHandler.ClipSkillSplash))
                {
                    float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(shooterPawn, targetPos);
                    EgoWeaponAnimationManager.Play(shooterPawn, shooterPawn.equipment?.Primary, SodaWeaponAnimHandler.ClipRangeShot, 22, aimAngle);
                }
                Vector3 dir = (targetPos - origin).Yto0();
                if (dir.sqrMagnitude < 0.001f)
                {
                    dir = Vector3.right;
                }
                dir.Normalize();

                Vector3 muzzlePos = origin + dir * 0.46f;
                WellCheersVfxUtility.SpawnMuzzleFizz(Caster.MapHeld, muzzlePos, dir);
                FleckMaker.ThrowDustPuffThick(muzzlePos, Caster.MapHeld, 0.34f, new Color(0.76f, 0.44f, 0.96f));
            }

            return fired;
        }
    }
}
