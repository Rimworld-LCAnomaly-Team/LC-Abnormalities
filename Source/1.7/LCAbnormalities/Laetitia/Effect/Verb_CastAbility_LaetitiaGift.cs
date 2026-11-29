using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    /// <summary>「送出礼物」重做蓄力动词：轻盈举枪聚能并在脚下展开心芒缎带光环。</summary>
    public class Verb_CastAbility_LaetitiaGift : Verb_CastAbility
    {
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
                    LaetitiaWeaponAnimHandler.ClipSkillWarmup,
                    warmupTicks,
                    aim,
                    requiredWarmupVerb: this);

                Map map = casterPawn.MapHeld;
                if (map != null && Laetitia.Def.ThingDefOf.LC_LaetitiaGiftChargeFX != null && casterPawn.PositionHeld.InBounds(map))
                {
                    if (GenSpawn.Spawn(Laetitia.Def.ThingDefOf.LC_LaetitiaGiftChargeFX, casterPawn.PositionHeld, map) is Thing_LaetitiaGiftCharge aura)
                    {
                        aura.Initialize(casterPawn, this, warmupTicks);
                    }
                }
            }

            return started;
        }
    }
}
