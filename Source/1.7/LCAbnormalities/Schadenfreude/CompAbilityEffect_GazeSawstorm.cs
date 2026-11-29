using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>
    /// 凝视主动技能「窥孔锯暴」效果处理器：
    /// 第 1 拍释放赤红锁孔凝视爆震并斩击切入，随后于第 12 / 24 / 36 tick 连续三次高速锯刃撕裂，
    /// 最终于第 48 tick 斩出红眸破裂终结连段，对已撕裂流血或被窥视目标造成额外暴虐红伤。
    /// </summary>
    public class CompAbilityEffect_GazeSawstorm : CompAbilityEffect
    {
        public new CompProperties_AbilityGazeSawstorm Props => (CompProperties_AbilityGazeSawstorm)props;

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
            Vector3 dir = (anchorPos - casterPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();
            float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;

            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == GazeWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, GazeWeaponAnimHandler.ClipSkillStorm, 96, aimAngle);
            }

            LCAbnormalitiesHelper.PlaySoundAt(SchadenfreudeDefOf.LC_Schadenfreude_Skill, caster);
            SchadenfreudeVfxUtility.SpawnKeyholePulse(map, anchorPos, scale: 3.1f, lifeTicks: 38, withEyeMedallion: true);
            SchadenfreudeVfxUtility.SpawnGazeSlash(map, Vector3.Lerp(casterPos, anchorPos, 0.65f), yaw, scale: 2.35f, flipSweep: false, lifeTicks: 18, spanRad: 2.5f);

            DamageDef skillDmg = SchadenfreudeDefOf.LC_Gaze_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(GazeWeaponAnimHandler.WeaponDefName);

            ApplySawSlice(map, caster, victim, anchorPos, Props.slashRadius, Props.openerDamageRange, Props.armorPenetration, skillDmg, weaponDef, yaw);

            if (SchadenfreudeDefOf.LC_GazeSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_GazeSkillRunnerFX, caster.PositionHeld, map) is Thing_GazeSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.slashRadius, Props.tickDamageRange, Props.finisherDamageRange, Props.armorPenetration, weaponDef);
                }
            }
        }

        internal static void ApplySawSlice(
            Map map,
            Pawn caster,
            Pawn primaryTarget,
            Vector3 center,
            float radius,
            FloatRange dmgRange,
            float armorPen,
            DamageDef dmgDef,
            ThingDef weaponDef,
            float yawDeg,
            float bonusMultiplier = 1.0f,
            int stunTicks = 0)
        {
            if (map == null || caster == null)
            {
                return;
            }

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
                    float dmg = dmgRange.RandomInRange * bonusMultiplier;
                    foe.TakeDamage(new DamageInfo(dmgDef, dmg, armorPen, yawDeg, caster, weapon: weaponDef));
                    if (!foe.Dead)
                    {
                        if (SchadenfreudeDefOf.LC_GazeRending != null)
                        {
                            LCAbnormalitiesHelper.ApplyOrRefreshHediff(foe, SchadenfreudeDefOf.LC_GazeRending, 0.45f);
                        }
                        if (stunTicks > 0)
                        {
                            foe.stances?.stunner?.StunFor(stunTicks, caster, addBattleLog: false);
                        }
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
