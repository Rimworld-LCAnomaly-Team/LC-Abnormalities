using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>「赎罪圣辉」蓄力动词：高举荆棘圣骨权杖祈祷聚光。</summary>
    public class Verb_CastAbility_PenitenceAbsolution : Verb_CastAbility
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
            if (started && CasterPawn != null && CasterPawn.equipment?.Primary != null &&
                CasterPawn.stances?.curStance is Stance_Warmup warmup && warmup.verb == this)
            {
                Vector3 targetPos = castTarg.IsValid ? castTarg.CenterVector3 : (CasterPawn.DrawPos + Vector3.right);
                float aim = EgoWeaponAnimationUtility.ResolveAimAngle(CasterPawn, targetPos);
                int warmupTicks = Mathf.Max(10, warmup.ticksLeft + 2);

                EgoWeaponAnimationManager.Play(
                    CasterPawn,
                    CasterPawn.equipment.Primary,
                    PenitenceWeaponAnimHandler.ClipSkillWarmup,
                    warmupTicks,
                    aim,
                    requiredWarmupVerb: this);

                Map map = CasterPawn.MapHeld;
                if (map != null)
                {
                    SoundDef shieldSfx = DefDatabase<SoundDef>.GetNamedSilentFail("LC_Sound_BulletShield");
                    shieldSfx?.PlayOneShot(new TargetInfo(CasterPawn.PositionHeld, map));

                    if (OneSin.Def.ThingDefOf.LC_PenitenceChargeAuraFX != null && CasterPawn.PositionHeld.InBounds(map))
                    {
                        if (GenSpawn.Spawn(OneSin.Def.ThingDefOf.LC_PenitenceChargeAuraFX, CasterPawn.PositionHeld, map) is Thing_PenitenceChargeAura aura)
                        {
                            aura.Initialize(CasterPawn, warmupTicks + 6);
                        }
                    }
                }
            }

            return started;
        }
    }
}
