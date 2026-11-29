using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OneSin.Effect
{
    /// <summary>
    /// 「忏悔」主动技能效果处理器：
    /// 第 1 拍圣光重槌镇压（白伤 + 十字闪光），第 20 tick 展开 3.8 格净罪光轮波，对敌军施以纯正白伤净罪与眩晕，并为持握者及友军疗愈伤势与精神。
    /// </summary>
    public class CompAbilityEffect_PenitenceAbsolution : CompAbilityEffect
    {
        public new CompProperties_AbilityPenitenceAbsolution Props => (CompProperties_AbilityPenitenceAbsolution)props;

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
            if (weapon != null && weapon.def?.defName == PenitenceWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, PenitenceWeaponAnimHandler.ClipSkillAbsolution, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(PenitenceWeaponAnimHandler.WeaponDefName);
            DefDatabase<SoundDef>.GetNamedSilentFail("LC_Sound_BulletShield")?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));

            if (OneSin.Def.ThingDefOf.LC_PenitenceHaloFX != null)
            {
                IntVec3 haloCell = anchorPos.ToIntVec3().ClampInsideMap(map);
                if (haloCell.InBounds(map) && GenSpawn.Spawn(OneSin.Def.ThingDefOf.LC_PenitenceHaloFX, haloCell, map) is Thing_PenitenceHaloFX fx)
                {
                    fx.Initialize(anchorPos, haloScale: 2.6f, duration: 22, haloMode: 0f);
                }
            }

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, Props.smiteDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
            }

            if (OneSin.Def.ThingDefOf.LC_PenitenceSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(OneSin.Def.ThingDefOf.LC_PenitenceSkillRunnerFX, caster.PositionHeld, map) is Thing_PenitenceSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.absolutionRadius, Props.sanctumDamageRange, Props.armorPenetration, Props.healAmount, weaponDef);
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
