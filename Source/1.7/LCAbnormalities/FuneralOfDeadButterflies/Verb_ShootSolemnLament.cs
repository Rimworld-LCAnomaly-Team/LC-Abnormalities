using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>圣宣（Solemn Lament）E.G.O. 普通射击动词：每次连射触发双枪交替上跳后坐动作。</summary>
    public class Verb_ShootSolemnLament : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && Caster is Pawn casterPawn && casterPawn.equipment?.Primary is ThingWithComps weapon &&
                weapon.def?.defName == SolemnLamentWeaponAnimHandler.WeaponDefName &&
                !EgoWeaponAnimationManager.IsPlaying(casterPawn, SolemnLamentWeaponAnimHandler.ClipSkillWarmup) &&
                !EgoWeaponAnimationManager.IsPlaying(casterPawn, SolemnLamentWeaponAnimHandler.ClipSkillRequiem))
            {
                Vector3 targetPos = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (casterPawn.DrawPos.Yto0() + Vector3.right);
                float aim = EgoWeaponAnimationUtility.ResolveAimAngle(casterPawn, targetPos);
                EgoWeaponAnimationManager.Play(casterPawn, weapon, SolemnLamentWeaponAnimHandler.ClipRangeShot, 20, aim);
            }

            return fired;
        }
    }
}
