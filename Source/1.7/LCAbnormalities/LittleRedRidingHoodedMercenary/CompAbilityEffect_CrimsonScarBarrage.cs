using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>
    /// 赤红疤痕 E.G.O. 武器主动技能「猩红狩猎连射」：
    /// 近距触发“猩红双镰交叉连斩 + 贴脸双联手炮齐射”，中远距触发“双联手炮连射 + 跨步回旋飞镰”。
    /// </summary>
    public class CompAbilityEffect_CrimsonScarBarrage : CompAbilityEffect
    {
        public new CompProperties_AbilityCrimsonScarBarrage Props => (CompProperties_AbilityCrimsonScarBarrage)props;

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            base.Apply(target, dest);

            Pawn caster = parent?.pawn;
            Pawn victim = target.Pawn;
            if (caster == null || victim == null || victim.Dead || victim.Destroyed)
            {
                return;
            }

            Map map = victim.MapHeld ?? caster.MapHeld;
            Vector3 casterPos = caster.DrawPos.Yto0();
            Vector3 victimPos = victim.DrawPos.Yto0();
            float dist = (victimPos - casterPos).magnitude;
            bool isCloseRange = dist <= Props.closeRangeThreshold;

            float hpPct = caster.health?.summaryHealth?.SummaryHealthPercent ?? 1f;
            bool berserk = hpPct < 0.55f;
            float missingFraction = Mathf.Clamp01(1f - hpPct);
            float bonusMult = 1f + Mathf.Clamp01(missingFraction / 0.6f) * 0.50f;

            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, victimPos);
            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == CrimsonScarWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(
                    caster,
                    weapon,
                    isCloseRange ? CrimsonScarWeaponAnimHandler.ClipSkillClose : CrimsonScarWeaponAnimHandler.ClipSkillRanged,
                    isCloseRange ? 126 : 108,
                    aimAngle,
                    variant: berserk ? 1 : 0);
            }

            // Beat 1 executes synchronously on Apply so single-tick callers/tests observe immediate impact
            if (isCloseRange)
            {
                ExecuteSickleBeat(caster, victim, Props.sickleDamageRange.RandomInRange * bonusMult, Props.armorPenetration, berserk, flipSweep: false);
            }
            else
            {
                ExecuteShotgunBeat(caster, victim, Props.shotDamageRange.RandomInRange * bonusMult, Props.armorPenetration, berserk);
            }

            if (map != null && LittleRedDefOf.LC_CrimsonScarSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(LittleRedDefOf.LC_CrimsonScarSkillRunnerFX, caster.PositionHeld, map) is Thing_CrimsonScarSkillRunner runner)
                {
                    runner.Initialize(
                        caster,
                        victim,
                        isCloseRange,
                        Props.sickleDamageRange,
                        Props.shotDamageRange,
                        Props.armorPenetration,
                        bonusMult,
                        berserk);
                }
            }
        }

        internal static void ExecuteSickleBeat(Pawn caster, Pawn victim, float damage, float armorPen, bool berserk, bool flipSweep)
        {
            if (caster == null || victim == null || victim.Dead || victim.Destroyed || !victim.Spawned)
            {
                return;
            }

            Map map = victim.MapHeld ?? caster.MapHeld;
            if (map == null)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 vPos = victim.DrawPos.Yto0();
            Vector3 dir = (vPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            float yaw = LittleRedVfxUtility.VectorToYawDeg(dir);
            SoundDef sfx = berserk ? LittleRedDefOf.LC_LittleRed_AtkPower : (flipSweep ? LittleRedDefOf.LC_LittleRed_Atk2 : LittleRedDefOf.LC_LittleRed_Atk1);
            LCAbnormalitiesHelper.PlaySoundAt(sfx, victim);

            LittleRedVfxUtility.SpawnSlash(
                map,
                Vector3.Lerp(cPos, vPos, 0.58f),
                yaw,
                scale: berserk ? 2.55f : 2.15f,
                flipSweep: flipSweep,
                berserk: berserk,
                lifeTicks: berserk ? 17 : 14,
                spanRad: berserk ? 2.95f : 2.55f);
            LittleRedVfxUtility.SpawnImpactBurst(map, vPos, berserk ? 1.35f : 1.05f, berserk);

            DamageDef skillDmg = LittleRedDefOf.LC_CrimsonScar_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            ThingDef weaponDef = caster.equipment?.Primary?.def;
            victim.TakeDamage(new DamageInfo(skillDmg, damage, armorPen, instigator: caster, weapon: weaponDef));

            if (berserk)
            {
                List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
                for (int i = 0; i < nearby.Count; i++)
                {
                    Pawn other = nearby[i];
                    if (other == null || other == caster || other == victim || other.Dead || other.Destroyed || !other.Spawned)
                    {
                        continue;
                    }

                    if (!other.HostileTo(caster))
                    {
                        continue;
                    }

                    if (other.Position.DistanceTo(victim.Position) <= 2.4f)
                    {
                        other.TakeDamage(new DamageInfo(skillDmg, Mathf.Max(4f, damage * 0.65f), armorPen, instigator: caster, weapon: weaponDef));
                        LittleRedVfxUtility.SpawnImpactBurst(map, other.DrawPos.Yto0(), 1.0f, berserk: true);
                        break;
                    }
                }
            }
        }

        internal static void ExecuteShotgunBeat(Pawn caster, Pawn victim, float damage, float armorPen, bool berserk)
        {
            if (caster == null || caster.Dead || !caster.Spawned || victim == null || victim.Dead || victim.Destroyed || !victim.Spawned)
            {
                return;
            }

            Map map = victim.MapHeld ?? caster.MapHeld;
            if (map == null)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 vPos = victim.DrawPos.Yto0();
            Vector3 dir = (vPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            Vector3 muzzlePos = cPos + dir * 0.58f;
            LCAbnormalitiesHelper.PlaySoundAt(LittleRedDefOf.LC_LittleRed_Gun, caster);
            LittleRedVfxUtility.SpawnShotgunCone(
                map,
                muzzlePos,
                dir,
                length: berserk ? 5.0f : 3.9f,
                width: berserk ? 2.45f : 1.90f,
                spread: berserk ? 0.68f : 0.54f,
                berserk: berserk,
                lifeTicks: berserk ? 16 : 13);
            FleckMaker.ThrowSmoke(muzzlePos, map, berserk ? 1.2f : 0.9f);
            LittleRedVfxUtility.SpawnImpactBurst(map, vPos, berserk ? 1.40f : 1.05f, berserk);

            DamageDef skillDmg = LittleRedDefOf.LC_CrimsonScar_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            ThingDef weaponDef = caster.equipment?.Primary?.def;
            victim.TakeDamage(new DamageInfo(skillDmg, damage, armorPen, instigator: caster, weapon: weaponDef));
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

            if (parent?.pawn != null && !pawn.HostileTo(parent.pawn) && pawn.Faction == parent.pawn.Faction)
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
