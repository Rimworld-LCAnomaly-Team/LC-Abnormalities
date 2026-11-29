using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>蕾蒂希娅 E.G.O. 武器普通射击动词：开火时播放后坐回弹动作并绽放枪口心芒。</summary>
    public class Verb_ShootLaetitia : Verb_Shoot
    {
        protected override bool TryCastShot()
        {
            bool fired = base.TryCastShot();
            if (fired && Caster is Pawn casterPawn && casterPawn.equipment?.Primary is ThingWithComps weapon &&
                weapon.def?.defName == LaetitiaWeaponAnimHandler.WeaponDefName)
            {
                Vector3 targetPos = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (casterPawn.DrawPos.Yto0() + Vector3.right);

                if (!EgoWeaponAnimationManager.IsPlaying(casterPawn, LaetitiaWeaponAnimHandler.ClipSkillWarmup)
                    && !EgoWeaponAnimationManager.IsPlaying(casterPawn, LaetitiaWeaponAnimHandler.ClipSkillGift))
                {
                    float aim = EgoWeaponAnimationUtility.ResolveAimAngle(casterPawn, targetPos);
                    EgoWeaponAnimationManager.Play(casterPawn, weapon, LaetitiaWeaponAnimHandler.ClipRangeShot, 28, aim);
                }

                Map map = casterPawn.MapHeld;
                if (map != null)
                {
                    Vector3 cPos = casterPawn.DrawPos.Yto0();
                    Vector3 dir = (targetPos - cPos).Yto0();
                    if (dir.sqrMagnitude < 0.001f)
                    {
                        dir = Vector3.right;
                    }
                    dir.Normalize();
                    LaetitiaVfxUtility.SpawnHeartBloom(map, cPos + dir * 0.65f, scale: 0.85f, lifeTicks: 10);
                }
            }

            return fired;
        }
    }
}
