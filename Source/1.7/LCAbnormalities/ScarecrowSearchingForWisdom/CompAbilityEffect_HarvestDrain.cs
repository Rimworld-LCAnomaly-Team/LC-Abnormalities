using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    /// <summary>
    /// 收获主动技能「智慧收割」效果处理器：
    /// 第 1 拍狠耙贯入目标并展开汲取脉动光环，第 16 与 32 tick 连续两次吸取敌军黑伤并将活力与心智反哺持握者。
    /// </summary>
    public class CompAbilityEffect_HarvestDrain : CompAbilityEffect
    {
        public new CompProperties_AbilityHarvestDrain Props => (CompProperties_AbilityHarvestDrain)props;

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
            if (weapon != null && weapon.def?.defName == HarvestWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, HarvestWeaponAnimHandler.ClipSkillDrain, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(HarvestWeaponAnimHandler.WeaponDefName);
            ScarecrowDefOf.LC_Scarecrow_SpearHit?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            ScarecrowVfxUtility.SpawnDrainAura(map, anchorPos, scale: 2.65f, lifeTicks: 48);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage, Props.openerDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
                if (!victim.Dead && !victim.Destroyed)
                {
                    victim.stances?.stunner?.StunFor(45, caster, addBattleLog: false);
                }
            }

            if (ScarecrowDefOf.LC_HarvestSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(ScarecrowDefOf.LC_HarvestSkillRunnerFX, caster.PositionHeld, map) is Thing_HarvestSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.drainRadius, Props.siphonDamageRange, Props.armorPenetration, weaponDef);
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
