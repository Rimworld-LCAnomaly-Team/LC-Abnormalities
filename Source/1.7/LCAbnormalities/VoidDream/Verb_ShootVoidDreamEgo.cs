using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.VoidDream
{
    /// <summary>E.G.O. 武器“梦乡（Engulfing Dream）”开火动词：在公鸡喙口喷射紫白声波环（BakuWeaponEffect）。</summary>
    public class Verb_ShootVoidDreamEgo : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && caster != null && caster.Spawned && caster.Map != null)
            {
                Vector3 shotTarget = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (caster.DrawPos.Yto0() + Vector3.right);
                if (caster is Pawn shooterPawn &&
                    !EgoWeaponAnimationManager.IsPlaying(shooterPawn, VoidDreamWeaponAnimHandler.ClipSkillWarmup) &&
                    !EgoWeaponAnimationManager.IsPlaying(shooterPawn, VoidDreamWeaponAnimHandler.ClipSkillLullaby))
                {
                    float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(shooterPawn, shotTarget);
                    EgoWeaponAnimationManager.Play(shooterPawn, shooterPawn.equipment?.Primary, VoidDreamWeaponAnimHandler.ClipRangeShot, 24, aimAngle);
                }
                Vector3 origin = caster.DrawPos.Yto0();
                Vector3 aim = currentTarget.CenterVector3.Yto0() - origin;
                Vector3 dir = aim.sqrMagnitude > 0.001f ? aim.normalized : Vector3.right;
                Vector3 muzzlePos = origin + dir * 0.58f;

                VoidDreamVfxUtility.SpawnCrowWave(
                    caster.Map,
                    muzzlePos,
                    radius: 0.85f,
                    duration: 16,
                    color: new Color(0.82f, 0.62f, 1.0f, 0.92f),
                    accentColor: new Color(0.62f, 0.95f, 0.96f, 0.88f),
                    coreColor: new Color(1.0f, 0.98f, 1.0f, 1.0f),
                    intensity: 1.25f);
                FleckMaker.ThrowDustPuffThick(muzzlePos, caster.Map, 0.42f, new Color(0.86f, 0.72f, 1.0f));
            }
            return fired;
        }
    }
}
