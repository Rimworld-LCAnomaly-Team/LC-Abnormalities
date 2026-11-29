using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace NothingThere.Combat
{
    /// <summary>
    /// 拟态主动技能「再见。」起手动词：进入读条瞬间触发大幅后仰+脑后高举巨剑动画与血气聚拢特效。
    /// </summary>
    public class Verb_CastAbilityTouch_MimicryGoodbye : Verb_CastAbilityTouch
    {
        public override bool TryStartCastOn(LocalTargetInfo castTarg, LocalTargetInfo destTarg, bool surpriseAttack = false, bool canHitNonTargetPawns = true, bool preventFriendlyFire = false, bool nonInterruptingSelfCast = false)
        {
            bool started = base.TryStartCastOn(castTarg, destTarg, surpriseAttack, canHitNonTargetPawns, preventFriendlyFire, nonInterruptingSelfCast);
            if (started && Caster is Pawn casterPawn && casterPawn.equipment?.Primary != null &&
                casterPawn.stances?.curStance is Stance_Warmup warmup && warmup.verb == this)
            {
                Vector3 targetPos = castTarg.IsValid ? castTarg.CenterVector3 : (casterPawn.DrawPos + Vector3.right);
                float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(casterPawn, targetPos);
                int warmupTicks = Mathf.Max(12, warmup.ticksLeft + 2);

                EgoWeaponAnimationManager.Play(
                    casterPawn,
                    casterPawn.equipment.Primary,
                    NothingThere.Effect.MimicryWeaponAnimHandler.ClipGoodbyeWindup,
                    warmupTicks,
                    aimAngle,
                    requiredWarmupVerb: this);

                NothingThere.Effect.MimicryVfxUtility.SpawnChargeAura(casterPawn, this, warmupTicks);
                LCAbnormalitiesHelper.PlaySoundAt(Def.SoundDefOf.NothingThere_GoodbyeCast, casterPawn);
            }

            return started;
        }
    }
}
