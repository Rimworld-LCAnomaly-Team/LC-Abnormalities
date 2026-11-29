using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 霜之碎片主动技能「极寒决斗」效果处理器：
    /// 第 1 拍极寒长矛贯刺爆发冰霜碎瓣并施加迟缓，第 18 tick 引爆三阶冰吻霜裂对 3.2 格敌军造成白伤与眩晕。
    /// </summary>
    public class CompAbilityEffect_FrostSplinterDuel : CompAbilityEffect
    {
        public new CompProperties_AbilityFrostSplinterDuel Props => (CompProperties_AbilityFrostSplinterDuel)props;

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
            if (weapon != null && weapon.def?.defName == FrostSplinterWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, FrostSplinterWeaponAnimHandler.ClipSkillPierce, 84, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(FrostSplinterWeaponAnimHandler.WeaponDefName);
            SnowQueenDefOf.LC_SnowQueen_Win_Sword?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));
            SnowQueenVfxUtility.SpawnFrostSplinterHit(map, anchorPos);

            if (victim != null && !victim.Dead && !victim.Destroyed)
            {
                victim.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, Props.lanceDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
                if (!victim.Dead && SnowQueenDefOf.LC_FrostSlow != null)
                {
                    LCAbnormalitiesHelper.ApplyOrRefreshHediff(victim, SnowQueenDefOf.LC_FrostSlow, 1f);
                }
            }

            if (SnowQueenVfxDefOf.LC_FrostSplinterSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(SnowQueenVfxDefOf.LC_FrostSplinterSkillRunnerFX, caster.PositionHeld, map) is Thing_FrostSplinterSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.burstRadius, Props.shatterDamageRange, Props.armorPenetration, weaponDef);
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
