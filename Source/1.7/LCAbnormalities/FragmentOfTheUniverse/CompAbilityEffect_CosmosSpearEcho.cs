using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    /// <summary>
    /// 「宇宙之矛」主动技能效果处理器：
    /// 第 1 拍长矛贯刺单体（黑伤），第 20 tick 激发半径 3.2 格宇宙咏叹震荡波（黑伤 + 晕眩）。
    /// </summary>
    public class CompAbilityEffect_CosmosSpearEcho : CompAbilityEffect
    {
        public new CompProperties_AbilityCosmosSpearEcho Props => (CompProperties_AbilityCosmosSpearEcho)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);

            Pawn caster = parent?.pawn;
            Pawn victim = target.Pawn;
            if (caster == null || caster.Dead || !caster.Spawned)
            {
                return;
            }

            Map map = caster.MapHeld;
            if (map == null)
            {
                return;
            }

            Vector3 anchorPos = victim != null && victim.Spawned ? victim.DrawPos.Yto0() : target.CenterVector3.Yto0();
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos);
            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == CosmosSpearWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, CosmosSpearWeaponAnimHandler.ClipSkillEcho, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(CosmosSpearWeaponAnimHandler.WeaponDefName);
            FragmentOfTheUniverseDefOf.LC_Cosmos_SpearHit?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            FragmentOfTheUniverseVfxUtility.SpawnSongWave(map, anchorPos, 2.25f, 24);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, Props.pierceDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
            }

            if (FragmentOfTheUniverseDefOf.LC_CosmosSpearSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(FragmentOfTheUniverseDefOf.LC_CosmosSpearSkillRunnerFX, caster.PositionHeld, map) is Thing_CosmosSpearSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.echoRadius, Props.echoDamageRange, Props.armorPenetration, weaponDef);
                }
            }
        }

        public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest) => Valid(target);

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            Pawn pawn = target.Pawn;
            if (pawn == null || pawn.Dead)
            {
                if (throwMessages && pawn != null)
                {
                    Messages.Message("LC_EgoSkill_TargetMustBeAlive".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
                }
                return false;
            }

            if (parent?.pawn != null && pawn.Faction != null && pawn.Faction == parent.pawn.Faction)
            {
                if (throwMessages)
                {
                    Messages.Message("LC_EgoSkill_CannotTargetAlly".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
                }
                return false;
            }

            return true;
        }

        public override bool AICanTargetNow(LocalTargetInfo target)
        {
            return Valid(target, false) && parent?.pawn != null && target.Pawn.HostileTo(parent.pawn);
        }
    }
}
