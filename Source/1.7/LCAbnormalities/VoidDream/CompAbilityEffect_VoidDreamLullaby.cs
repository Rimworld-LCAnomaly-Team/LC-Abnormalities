using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.VoidDream
{
    /// <summary>
    /// 「梦乡」主动技能效果处理器：
    /// 第 1 拍绽放蓝紫催眠音浪冲击（白伤），第 26 tick 在目标中心撕裂噩梦精神崩解波（白伤 + 晕眩）。
    /// </summary>
    public class CompAbilityEffect_VoidDreamLullaby : CompAbilityEffect
    {
        public new CompProperties_AbilityVoidDreamLullaby Props => (CompProperties_AbilityVoidDreamLullaby)props;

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
            if (weapon != null && weapon.def?.defName == VoidDreamWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, VoidDreamWeaponAnimHandler.ClipSkillLullaby, 88, aimAngle);
            }

            ThingDef weaponDef = weapon?.def ?? DefDatabase<ThingDef>.GetNamedSilentFail(VoidDreamWeaponAnimHandler.WeaponDefName);
            VoidDreamDefOf.LC_VoidDream_Shout?.PlayOneShot(new TargetInfo(caster.PositionHeld, map));

            VoidDreamVfxUtility.SpawnCrowWave(
                map,
                anchorPos,
                radius: Props.burstRadius,
                duration: 40,
                color: new Color(0.80f, 0.58f, 1.0f, 1.0f),
                accentColor: new Color(0.55f, 0.96f, 0.92f, 1.0f),
                coreColor: new Color(1.0f, 0.98f, 1.0f, 1.0f),
                intensity: 1.48f);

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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= Props.burstRadius * Props.burstRadius)
                {
                    foe.TakeDamage(new DamageInfo(LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage, Props.sleepDamageRange.RandomInRange, Props.armorPenetration, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(35, caster, addBattleLog: false);
                    }
                }
            }

            if (VoidDreamDefOf.LC_VoidDreamSkillRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(VoidDreamDefOf.LC_VoidDreamSkillRunnerFX, caster.PositionHeld, map) is Thing_VoidDreamSkillRunner runner)
                {
                    runner.Initialize(caster, victim, anchorPos, Props.burstRadius, Props.nightmareDamageRange, Props.armorPenetration, weaponDef);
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
