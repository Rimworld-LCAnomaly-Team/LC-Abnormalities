using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    /// <summary>
    /// 目灯主动技能「提灯引渡」效果处理器：
    /// 第 1 拍释放 5.5 格范围黄金惑光波晕眩敌军并施加「目灯凝视」，
    /// 第 2 拍（26 ticks 后）随巨型铜灯砸下造成毁灭性黑伤冲击（对受凝视目标 +30% 增伤）。
    /// </summary>
    public class CompAbilityEffect_LampSalvation : CompAbilityEffect
    {
        public new CompProperties_AbilityLampSalvation Props => (CompProperties_AbilityLampSalvation)props;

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
            if (weapon != null && weapon.def?.defName == LampWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, LampWeaponAnimHandler.ClipSkillSlam, 96, aimAngle);
            }

            // Beat 1: glowing golden lantern allure pulse around caster (dazes + stuns hostile foes)
            BigBirdVfxUtility.SpawnEnchantWave(map, casterPos, Props.pulseRadius, duration: 48, intensity: 1.65f);
            DamageDef skillDmg = BigBirdDefOf.LC_Lamp_SkillBlack ?? LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(LampWeaponAnimHandler.WeaponDefName);

            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned || !foe.HostileTo(caster))
                {
                    continue;
                }

                if ((foe.DrawPos.Yto0() - casterPos).sqrMagnitude <= Props.pulseRadius * Props.pulseRadius)
                {
                    if (BigBirdDefOf.LC_LampDazed != null)
                    {
                        LCAbnormalitiesHelper.ApplyOrRefreshHediff(foe, BigBirdDefOf.LC_LampDazed, 1.0f);
                        BigBirdVfxUtility.SpawnLampEyeMark(foe, duration: 90);
                    }
                    foe.stances?.stunner?.StunFor(60, caster, addBattleLog: false);
                    foe.TakeDamage(new DamageInfo(skillDmg, Props.pulseDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
                }
            }

            if (BigBirdDefOf.LC_LampSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(BigBirdDefOf.LC_LampSkillRunnerFX, caster.PositionHeld, map) is Thing_LampSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.slamRadius, Props.slamDamageRange, Props.armorPenetration, weaponDef);
                }
            }
        }

        public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
        {
            return Valid(target);
        }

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
