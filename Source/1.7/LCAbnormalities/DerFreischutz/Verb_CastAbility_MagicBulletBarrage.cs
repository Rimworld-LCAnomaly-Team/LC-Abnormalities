using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.DerFreischutz
{
    /// <summary>「魔弹齐射」蓄力动词：举枪凝聚双层符文阵并在击发前收束。</summary>
    public class Verb_CastAbility_MagicBulletBarrage : Verb_CastAbility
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
            if (started && Caster is Pawn casterPawn && casterPawn.equipment?.Primary != null &&
                casterPawn.stances?.curStance is Stance_Warmup warmup && warmup.verb == this)
            {
                Vector3 targetPos = castTarg.IsValid ? castTarg.CenterVector3 : (casterPawn.DrawPos + Vector3.right);
                float aim = EgoWeaponAnimationUtility.ResolveAimAngle(casterPawn, targetPos);
                int warmupTicks = Mathf.Max(10, warmup.ticksLeft + 2);

                EgoWeaponAnimationManager.Play(
                    casterPawn,
                    casterPawn.equipment.Primary,
                    MagicBulletWeaponAnimHandler.ClipSkillWarmup,
                    warmupTicks,
                    aim,
                    requiredWarmupVerb: this);

                Map map = casterPawn.MapHeld;
                if (map != null)
                {
                    if (activeWarmupPortal != null && !activeWarmupPortal.Destroyed)
                    {
                        activeWarmupPortal.CancelEarly();
                    }

                    activeWarmupPortal = MagicBulletVfxUtility.SpawnWarmupPortal(map, casterPawn, this, castTarg, 1.05f);
                    TargetInfo loc = new TargetInfo(casterPawn.PositionHeld, map);
                    DerFreischutzDefOf.LC_DerFreischutz_Portal?.PlayOneShot(loc);
                    DerFreischutzDefOf.LC_DerFreischutz_WeaponCharge?.PlayOneShot(loc);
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

            return base.TryCastShot();
        }
    }
}
