using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Ppodae
{
    /// <summary>
    /// 「好可爱」主动技能效果处理器：
    /// 第 1 拍、第 14 tick 连续凶猛红伤撕抓，第 28 tick 魔犬重爪扑杀震撼地面，造成大范围红伤与眩晕。
    /// </summary>
    public class CompAbilityEffect_SoCuteMaul : CompAbilityEffect
    {
        public new CompProperties_AbilitySoCuteMaul Props => (CompProperties_AbilitySoCuteMaul)props;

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
            if (weapon != null && weapon.def?.defName == SoCuteWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, SoCuteWeaponAnimHandler.ClipSkillMaul, 84, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(SoCuteWeaponAnimHandler.WeaponDefName);
            PpodaeDefOf.LC_Ppodae_Atk?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            PpodaeVfxUtility.SpawnSlamBurst(map, anchorPos, 1.45f, 16);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, Props.slashDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
            }

            if (PpodaeDefOf.LC_SoCuteSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(PpodaeDefOf.LC_SoCuteSkillRunnerFX, caster.PositionHeld, map) is Thing_SoCuteSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.maulRadius, Props.slashDamageRange, Props.slamDamageRange, Props.armorPenetration, weaponDef);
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
