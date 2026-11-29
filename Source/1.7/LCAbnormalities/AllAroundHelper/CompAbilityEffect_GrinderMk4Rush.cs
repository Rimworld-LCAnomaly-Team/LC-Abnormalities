using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>
    /// 研磨机 Mk4 主动技能「过载突切」效果处理器：
    /// 第 1 拍甩出冲刺光影轨迹与旋转锯阵切入敌群，随后连续三拍高速猩红锯切，第 44 tick 过载终结重斩。
    /// </summary>
    public class CompAbilityEffect_GrinderMk4Rush : CompAbilityEffect
    {
        public new CompProperties_AbilityGrinderMk4Rush Props => (CompProperties_AbilityGrinderMk4Rush)props;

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

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 anchorPos = victim != null && victim.Spawned ? victim.DrawPos.Yto0() : target.CenterVector3.Yto0();
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos);
            Vector3 dir = (anchorPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();
            float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;

            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == GrinderMk4WeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, GrinderMk4WeaponAnimHandler.ClipSkillRush, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(GrinderMk4WeaponAnimHandler.WeaponDefName);
            AllAroundHelperDefOf.LC_AllAroundHelper_GageMax?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            AllAroundHelperVfxUtility.SpawnDashTrail(map, cPos, anchorPos, width: 1.95f, lifeTicks: 22);
            AllAroundHelperVfxUtility.SpawnGrinderFlurry(map, anchorPos, yaw);

            ApplySawBurst(map, caster, victim, anchorPos, Props.shredRadius, Props.openerDamageRange, Props.armorPenetration, weaponDef, yaw);

            if (AllAroundHelperDefOf.LC_GrinderMk4SkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_GrinderMk4SkillRunnerFX, caster.PositionHeld, map) is Thing_GrinderMk4SkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.shredRadius, Props.pulseDamageRange, Props.finaleDamageRange, Props.armorPenetration, weaponDef);
                }
            }
        }

        internal static void ApplySawBurst(
            Map map,
            Pawn caster,
            Pawn primaryTarget,
            Vector3 center,
            float radius,
            FloatRange dmgRange,
            float armorPen,
            ThingDef weaponDef,
            float yawDeg,
            int stunTicks = 0)
        {
            if (map == null || caster == null)
            {
                return;
            }

            DamageDef redDef = LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            List<Pawn> candidates = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned)
                {
                    continue;
                }
                if (foe != primaryTarget && !foe.HostileTo(caster))
                {
                    continue;
                }

                if ((foe.DrawPos.Yto0() - center).sqrMagnitude <= radius * radius)
                {
                    foe.TakeDamage(new DamageInfo(redDef, dmgRange.RandomInRange, armorPen, yawDeg, caster, weapon: weaponDef));
                    if (!foe.Dead && stunTicks > 0)
                    {
                        foe.stances?.stunner?.StunFor(stunTicks, caster, addBattleLog: false);
                    }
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
