using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScorchedGirl
{
    /// <summary>
    /// 「终末火柴之光」主动技能效果处理器：
    /// 第 1 拍锁定目标并重击直伤，第 12 tick 加农炮吼喷出膛口火流，第 24 tick 在目标脚下引爆 3.8 格赤焰爆破（红伤 + 晕眩）。
    /// </summary>
    public class CompAbilityEffect_FourthMatchIgnition : CompAbilityEffect
    {
        public new CompProperties_AbilityFourthMatchIgnition Props => (CompProperties_AbilityFourthMatchIgnition)props;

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
            if (weapon != null && weapon.def?.defName == FourthMatchWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, FourthMatchWeaponAnimHandler.ClipSkillIgnition, 86, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(FourthMatchWeaponAnimHandler.WeaponDefName);
            ScorchedGirlDefOf.LC_ScorchedGirl_Prime?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            ScorchedGirlVfx.SpawnEmberSpark(caster.DrawPos.Yto0(), map, 0.9f);
            ScorchedGirlVfx.SpawnWarningMark(anchorPos, map, 1.35f);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, Props.directDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
            }

            if (ScorchedGirlDefOf.LC_FourthMatchSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(ScorchedGirlDefOf.LC_FourthMatchSkillRunnerFX, caster.PositionHeld, map) is Thing_FourthMatchSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.burnRadius, Props.explosionDamageRange, Props.armorPenetration, weaponDef);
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
