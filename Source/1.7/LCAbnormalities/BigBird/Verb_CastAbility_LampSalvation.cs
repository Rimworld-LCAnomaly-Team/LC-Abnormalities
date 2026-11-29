using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    /// <summary>目灯主动技能「提灯引渡」蓄力动词：高举明灯摇曳并唤出三枚金色环绕眼眸印记。</summary>
    public class Verb_CastAbility_LampSalvation : Verb_CastAbility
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
                    LampWeaponAnimHandler.ClipSkillWarmup,
                    warmupTicks,
                    aim,
                    requiredWarmupVerb: this);

                Map map = casterPawn.MapHeld;
                if (map != null && BigBirdDefOf.LC_LampSkillBeaconFX != null && casterPawn.PositionHeld.InBounds(map))
                {
                    if (GenSpawn.Spawn(BigBirdDefOf.LC_LampSkillBeaconFX, casterPawn.PositionHeld, map) is Thing_LampSkillBeacon beacon)
                    {
                        beacon.Initialize(casterPawn, this, warmupTicks);
                    }
                }

                LCAbnormalitiesHelper.PlaySoundAt(BigBirdDefOf.LC_BigBird_Attract, casterPawn);
            }

            return started;
        }
    }
}
