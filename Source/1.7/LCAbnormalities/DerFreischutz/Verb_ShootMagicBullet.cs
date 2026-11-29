using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>
    /// 魔弹 E.G.O. 武器专用射击动词：瞄准蓄力期间在枪口展开克制的双层钢蓝符文魔法阵，击发瞬间收束闭合。
    /// </summary>
    public class Verb_ShootMagicBullet : Verb_Shoot
    {
        private Thing_MagicBulletPortal activeWarmupPortal;

        public override bool TryStartCastOn(
            LocalTargetInfo castTarg,
            LocalTargetInfo destTarg,
            bool surpriseAttack = false,
            bool canHitNonTargetPawns = true,
            bool preventFriendlyFire = false,
            bool nonInterruptingSelfCast = false)
        {
            bool started = base.TryStartCastOn(castTarg, destTarg, surpriseAttack, canHitNonTargetPawns, preventFriendlyFire, nonInterruptingSelfCast);
            if (started && CasterIsPawn && CasterPawn?.MapHeld != null && WarmupTime > 0f)
            {
                if (activeWarmupPortal != null && !activeWarmupPortal.Destroyed)
                {
                    activeWarmupPortal.CancelEarly();
                }

                activeWarmupPortal = MagicBulletVfxUtility.SpawnWarmupPortal(CasterPawn.MapHeld, CasterPawn, this, castTarg, 0.82f);
                TargetInfo castLoc = new TargetInfo(CasterPawn.PositionHeld, CasterPawn.MapHeld);
                if (DerFreischutzDefOf.LC_DerFreischutz_Portal != null)
                {
                    DerFreischutzDefOf.LC_DerFreischutz_Portal.PlayOneShot(castLoc);
                }
                if (DerFreischutzDefOf.LC_DerFreischutz_WeaponCharge != null)
                {
                    DerFreischutzDefOf.LC_DerFreischutz_WeaponCharge.PlayOneShot(castLoc);
                }

                ThingWithComps weapon = CasterPawn.equipment?.Primary;
                if (weapon != null && weapon.def?.defName == MagicBulletWeaponAnimHandler.WeaponDefName
                    && CasterPawn.stances?.curStance is Stance_Warmup warmup && warmup.verb == this
                    && !EgoWeaponAnimationManager.IsPlaying(CasterPawn, MagicBulletWeaponAnimHandler.ClipSkillWarmup)
                    && !EgoWeaponAnimationManager.IsPlaying(CasterPawn, MagicBulletWeaponAnimHandler.ClipSkillSalvo))
                {
                    Vector3 targetPos = castTarg.IsValid ? castTarg.CenterVector3 : (CasterPawn.DrawPos + Vector3.right);
                    float aim = EgoWeaponAnimationUtility.ResolveAimAngle(CasterPawn, targetPos);
                    int warmupTicks = Mathf.Max(10, warmup.ticksLeft + 2);
                    EgoWeaponAnimationManager.Play(CasterPawn, weapon, MagicBulletWeaponAnimHandler.ClipRangeWarmup, warmupTicks, aim, requiredWarmupVerb: this);
                }
            }

            return started;
        }

        protected override bool TryCastShot()
        {
            if (activeWarmupPortal != null && !activeWarmupPortal.Destroyed)
            {
                activeWarmupPortal.TriggerFireBurst();
                activeWarmupPortal = null;
            }

            bool fired = base.TryCastShot();
            if (fired && CasterIsPawn && CasterPawn?.equipment?.Primary is ThingWithComps weapon &&
                weapon.def?.defName == MagicBulletWeaponAnimHandler.WeaponDefName &&
                !EgoWeaponAnimationManager.IsPlaying(CasterPawn, MagicBulletWeaponAnimHandler.ClipSkillWarmup) &&
                !EgoWeaponAnimationManager.IsPlaying(CasterPawn, MagicBulletWeaponAnimHandler.ClipSkillSalvo))
            {
                Vector3 targetPos = currentTarget.IsValid
                    ? (currentTarget.HasThing && currentTarget.Thing.Spawned ? currentTarget.Thing.DrawPos.Yto0() : currentTarget.CenterVector3.Yto0())
                    : (CasterPawn.DrawPos.Yto0() + Vector3.right);
                float aim = EgoWeaponAnimationUtility.ResolveAimAngle(CasterPawn, targetPos);
                EgoWeaponAnimationManager.Play(CasterPawn, weapon, MagicBulletWeaponAnimHandler.ClipRangeShot, 38, aim);
            }

            return fired;
        }
    }
}
