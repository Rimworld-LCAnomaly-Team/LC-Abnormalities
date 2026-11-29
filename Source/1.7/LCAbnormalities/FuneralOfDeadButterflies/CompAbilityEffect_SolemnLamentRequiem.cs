using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.FuneralOfDeadButterflies
{
    /// <summary>
    /// 圣宣主动技能「死蝶哀歌」效果处理器：
    /// 第 0~30 tick 连续六拍交替倾泻黑白双色蝶弹（白伤/黑伤交替绽放），
    /// 第 38 tick 召唤亡蝶棺群奔涌洗礼目标及周围 3.0 格内敌对目标，完成白黑双伤镇压并眩晕敌军。
    /// </summary>
    public class CompAbilityEffect_SolemnLamentRequiem : CompAbilityEffect
    {
        public new CompProperties_AbilitySolemnLamentRequiem Props => (CompProperties_AbilitySolemnLamentRequiem)props;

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
            if (weapon != null && weapon.def?.defName == SolemnLamentWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, SolemnLamentWeaponAnimHandler.ClipSkillRequiem, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(SolemnLamentWeaponAnimHandler.WeaponDefName);
            FireButterflyShot(map, caster, victim, anchorPos, isBlack: false, Props.volleyDamageRange.RandomInRange, Props.armorPenetration, weaponDef);

            if (FuneralDefOf.LC_SolemnLamentSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(FuneralDefOf.LC_SolemnLamentSkillRunnerFX, caster.PositionHeld, map) is Thing_SolemnLamentSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.volleyDamageRange, Props.finaleDamageRange, Props.finaleRadius, Props.armorPenetration, weaponDef);
                }
            }
        }

        internal static void FireButterflyShot(
            Map map,
            Pawn caster,
            Pawn target,
            Vector3 anchorPos,
            bool isBlack,
            float dmg,
            float armorPen,
            ThingDef weaponDef)
        {
            if (map == null || caster == null || !caster.Spawned)
            {
                return;
            }

            Vector3 cPos = caster.DrawPos.Yto0();
            Vector3 dir = (anchorPos - cPos).Yto0();
            if (dir.sqrMagnitude < 0.001f)
            {
                dir = Vector3.right;
            }
            dir.Normalize();

            FuneralDefOf.LC_SolemnLament_Shoot?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            SoundDef bloomSfx = isBlack ? FuneralDefOf.LC_SolemnLament_BloomBlack : FuneralDefOf.LC_SolemnLament_BloomWhite;
            IntVec3 anchorCell = anchorPos.ToIntVec3().ClampInsideMap(map);
            if (anchorCell.InBounds(map))
            {
                bloomSfx?.PlayOneShot(new TargetInfo(anchorCell, map));
            }

            FuneralVfxUtility.SpawnMuzzleFlutter(map, cPos + dir * 0.45f, dir, isBlack);
            FuneralVfxUtility.SpawnTargetButterflyBloom(map, anchorPos + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, Rand.Range(-0.15f, 0.15f)), isBlack, scale: 1.15f, flutterCount: 3);

            if (target != null && !target.Dead && !target.Destroyed)
            {
                DamageDef damDef = isBlack ? LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage : LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage;
                float yaw = Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg;
                target.TakeDamage(new DamageInfo(damDef, dmg, armorPen, yaw, caster, weapon: weaponDef));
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
