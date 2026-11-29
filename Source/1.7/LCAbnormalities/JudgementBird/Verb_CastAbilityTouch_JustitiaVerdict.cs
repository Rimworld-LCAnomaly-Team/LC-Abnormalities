using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>正义裁决者主动技能「苍白裁决」起手动词，在读条阶段播放庄严蓄力站姿与头顶天平印记。</summary>
    public class Verb_CastAbilityTouch_JustitiaVerdict : Verb_CastAbilityTouch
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
                    JustitiaWeaponAnimHandler.ClipVerdictCharge,
                    warmupTicks,
                    aimAngle,
                    requiredWarmupVerb: this);

                if (casterPawn.MapHeld != null && JudgementBirdDefOf.LC_JustitiaChargeSigilFX != null &&
                    casterPawn.PositionHeld.InBounds(casterPawn.MapHeld))
                {
                    if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JustitiaChargeSigilFX, casterPawn.PositionHeld, casterPawn.MapHeld) is Thing_JustitiaChargeSigil sigil)
                    {
                        sigil.Initialize(casterPawn, this, warmupTicks);
                    }
                }

                LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_On, casterPawn);
            }

            return started;
        }
    }
}
