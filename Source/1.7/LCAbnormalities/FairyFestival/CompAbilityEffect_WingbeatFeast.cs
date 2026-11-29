using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>
    /// 「振翅」主动技能效果处理器：
    /// 第 1 拍与第 12 tick 左右交错挥出精灵翅刃斩击吸血，第 24 tick 释放腥红噬飨处决斩击全场敌军并大幅回复持握者生命。
    /// </summary>
    public class CompAbilityEffect_WingbeatFeast : CompAbilityEffect
    {
        public new CompProperties_AbilityWingbeatFeast Props => (CompProperties_AbilityWingbeatFeast)props;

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
            if (weapon != null && weapon.def?.defName == WingbeatWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, WingbeatWeaponAnimHandler.ClipSkillFeast, 86, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(WingbeatWeaponAnimHandler.WeaponDefName);
            FairyFestivalDefOf.LC_Wingbeat_Hit?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));

            Vector3 dir = (anchorPos - caster.DrawPos.Yto0()).Yto0();
            float yaw = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg : 0f;
            FairyFestivalVfxUtility.SpawnWingbeatSlash(map, anchorPos, yaw, scale: 1.75f, flipSweep: false, crimsonFeastMode: false, durationTicks: 16);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage, Props.slashDamageRange.RandomInRange, Props.armorPenetration, yaw, caster, weapon: weaponDef));
            }

            if (FairyFestivalDefOf.LC_WingbeatSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(FairyFestivalDefOf.LC_WingbeatSkillRunnerFX, caster.PositionHeld, map) is Thing_WingbeatSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.feastRadius, Props.slashDamageRange, Props.feastDamageRange, Props.armorPenetration, Props.healAmount, weaponDef);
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
