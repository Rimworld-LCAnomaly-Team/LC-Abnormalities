using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    /// <summary>
    /// 喙主动技能「惩戒连射」效果处理器：
    /// 第 1 拍至第 24 tick 连续打出 5 发高速纯白绯红点射，随后于第 32 tick 以猩红巨口噬咬终结，晕眩并重创 2.5 格范围敌军。
    /// </summary>
    public class CompAbilityEffect_BeakBarrage : CompAbilityEffect
    {
        public new CompProperties_AbilityBeakBarrage Props => (CompProperties_AbilityBeakBarrage)props;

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

            Vector3 casterPos = caster.DrawPos.Yto0();
            Vector3 anchorPos = victim != null && victim.Spawned ? victim.DrawPos.Yto0() : target.CenterVector3.Yto0();
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos);

            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == BeakWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, BeakWeaponAnimHandler.ClipSkillBarrage, 82, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(BeakWeaponAnimHandler.WeaponDefName);
            FireSinglePeckShot(map, caster, victim, anchorPos, Props.pelletDamageRange.RandomInRange, Props.armorPenetration, weaponDef, Vector3.zero);

            if (PunishingBirdDefOf.LC_BeakSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(PunishingBirdDefOf.LC_BeakSkillRunnerFX, caster.PositionHeld, map) is Thing_BeakSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.pelletDamageRange, Props.mawDamageRange, Props.mawRadius, Props.armorPenetration, weaponDef);
                }
            }
        }

        internal static void FireSinglePeckShot(
            Map map,
            Pawn caster,
            Pawn target,
            Vector3 targetPos,
            float dmg,
            float armorPen,
            ThingDef weaponDef,
            Vector3 spreadOffset)
        {
            if (map == null || caster == null || !caster.Spawned)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 hitPoint = targetPos.Yto0() + spreadOffset;
            Vector3 dir = (hitPoint - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            Vector3 muzzle = cPos + dir * 0.56f;
            if (PunishingBirdDefOf.LC_PunishingBird_BeakShot != null)
            {
                PunishingBirdDefOf.LC_PunishingBird_BeakShot.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            }
            BeakVfxUtility.SpawnTracer(map, muzzle, hitPoint, heavy: false);
            BeakVfxUtility.SpawnPeckBurst(map, muzzle, scale: 0.72f, lifeTicks: 7);
            BeakVfxUtility.SpawnPeckBurst(map, hitPoint, scale: 1.15f, lifeTicks: 11);

            if (target != null && !target.Dead && !target.Destroyed)
            {
                DamageDef redDef = LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
                float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
                target.TakeDamage(new DamageInfo(redDef, dmg, armorPen, yaw, caster, weapon: weaponDef));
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
