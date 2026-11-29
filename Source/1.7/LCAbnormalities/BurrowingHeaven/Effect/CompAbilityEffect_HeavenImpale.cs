using System.Collections.Generic;
using BurrowingHeaven.Def;
using LCAnomalyCore.DamageWorker;
using LCAnomalyCore.Render.Weapon;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace BurrowingHeaven.Effect
{
    /// <summary>
    /// 天堂主动技能「地棘贯狱」效果处理器：
    /// 第 1 拍以 6.8 格穿透腥红长枪沿直线贯穿路径敌军并压制晕眩，
    /// 第 2 拍（20 ticks 后）于目标脚下 3.2 格范围内破土喷涌毁灭性荆棘根刺群。
    /// </summary>
    public class CompAbilityEffect_HeavenImpale : CompAbilityEffect
    {
        public new CompProperties_AbilityHeavenImpale Props => (CompProperties_AbilityHeavenImpale)props;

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
            Vector3 dir = (anchorPos - casterPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos);
            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == HeavenWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, HeavenWeaponAnimHandler.ClipSkillSkewer, 90, aimAngle);
            }

            float yawDeg = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
            float lineLen = Mathf.Max(3.2f, Mathf.Min(Props.pierceRange, (anchorPos - casterPos).magnitude + 1.5f));
            HeavenVfxUtility.SpawnSpearThrust(map, casterPos + dir * 0.45f, yawDeg, lengthScale: lineLen, widthScale: 1.55f, lifeTicks: 22);
            Def.SoundDefOf.BurrowingHeaven_attack?.PlayOneShot(new TargetInfo(caster.Position, map));

            DamageDef skillDmg = Def.DamageDefOf.LC_Heaven_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(HeavenWeaponAnimHandler.WeaponDefName);

            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned)
                {
                    continue;
                }
                if (foe != victim && !foe.HostileTo(caster))
                {
                    continue;
                }

                Vector3 rel = foe.DrawPos.Yto0() - casterPos;
                float proj = Vector3.Dot(rel, dir);
                if (proj < -0.4f || proj > Props.pierceRange)
                {
                    continue;
                }

                float perpSq = (rel - dir * proj).sqrMagnitude;
                if (perpSq <= 1.25f * 1.25f)
                {
                    foe.stances?.stunner?.StunFor(55, caster, addBattleLog: false);
                    foe.TakeDamage(new DamageInfo(skillDmg, Props.lanceDamageRange.RandomInRange, Props.armorPenetration, yawDeg, caster, weapon: weaponDef));
                }
            }

            if (Def.ThingDefOf.LC_HeavenSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(Def.ThingDefOf.LC_HeavenSkillRunnerFX, caster.PositionHeld, map) is Thing_HeavenSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.eruptionRadius, Props.spireDamageRange, Props.armorPenetration, weaponDef);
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
