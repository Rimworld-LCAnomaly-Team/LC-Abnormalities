using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>
    /// 正义裁决者主动技能「苍白裁决」效果实现：
    /// 同步打出第 1 段高伤苍白裁决斩，并驱动后续横扫、突刺、高举蓄力与 7 连苍白风暴终结技。
    /// </summary>
    public class CompAbilityEffect_JustitiaVerdict : CompAbilityEffect
    {
        public new CompProperties_AbilityJustitiaVerdict Props => (CompProperties_AbilityJustitiaVerdict)props;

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
            Vector3 victimPos = victim.Spawned ? victim.DrawPos.Yto0() : victim.PositionHeld.ToVector3Shifted().Yto0();
            float aimAngle = EgoWeaponAnimationUtility.ResolveAimAngle(caster, victimPos);
            ThingWithComps weapon = caster.equipment?.Primary;
            if (weapon != null && weapon.def?.defName == JustitiaWeaponAnimHandler.WeaponDefName)
            {
                EgoWeaponAnimationManager.Play(caster, weapon, JustitiaWeaponAnimHandler.ClipVerdictFlurry, 150, aimAngle);
            }

            // Execute Beat 1 immediately on Apply so single-tick tests observe immediate Pale damage
            ExecutePaleCleaveBeat(caster, victim, victimPos, Props.openingPaleDamage, Props.cleaveRadius, maxSecondary: 2, isGolden: true, flipSweep: false, scale: 2.35f, sfx: JudgementBirdDefOf.LC_Justitia_Slash4 ?? JudgementBirdDefOf.LC_Justitia_Slash1);

            if (map != null && JudgementBirdDefOf.LC_JustitiaVerdictRunnerFX != null && caster.PositionHeld.InBounds(map))
            {
                if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JustitiaVerdictRunnerFX, caster.PositionHeld, map) is Thing_JustitiaVerdictRunner runner)
                {
                    runner.Initialize(
                        caster,
                        victim,
                        victimPos,
                        Props.sweepPaleDamage,
                        Props.stormTickPaleDamage,
                        Props.cleaveRadius);
                }
            }
        }

        internal static void ExecutePaleCleaveBeat(
            Pawn caster,
            Pawn primary,
            Vector3 anchorPos,
            float paleDamage,
            float radius,
            int maxSecondary,
            bool isGolden,
            bool flipSweep,
            float scale,
            SoundDef sfx,
            float spanRad = 2.65f)
        {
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
            Vector3 focusPos = (primary != null && primary.Spawned) ? primary.DrawPos.Yto0() : anchorPos;
            Vector3 dir = (focusPos - cPos).Yto0();
            float yaw = dir.sqrMagnitude > 0.001f ? Mathf.Atan2(-dir.z, dir.x) * Mathf.Rad2Deg : 0f;

            JudgementBirdVfxUtility.SpawnPaleSlash(
                map,
                focusPos,
                yaw + Rand.Range(-22f, 22f),
                scale,
                flipSweep: flipSweep,
                isGoldenVerdict: isGolden,
                lifeTicks: isGolden ? 18 : 13,
                spanRad: spanRad);

            if (sfx != null)
            {
                LCAbnormalitiesHelper.PlaySoundAt(sfx, caster);
            }

            DamageDef verdictDef = JudgementBirdDefOf.LC_Justitia_VerdictPale ?? LCAnomalyCore.Defs.DamageDefOf.LC_PaleDamage;
            ThingDef weaponDef = caster.equipment?.Primary?.def;

            if (primary != null && !primary.Dead && !primary.Destroyed && primary.Spawned &&
                (primary.DrawPos.Yto0() - cPos).sqrMagnitude <= (radius + 0.6f) * (radius + 0.6f))
            {
                primary.TakeDamage(new DamageInfo(verdictDef, paleDamage, 1f, instigator: caster, weapon: weaponDef));
            }

            if (maxSecondary <= 0)
            {
                return;
            }

            List<Pawn> nearby = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            int cleaved = 0;
            for (int i = 0; i < nearby.Count && cleaved < maxSecondary; i++)
            {
                Pawn other = nearby[i];
                if (other == null || other == caster || other == primary || other.Dead || other.Destroyed || !other.Spawned)
                {
                    continue;
                }

                if (!other.HostileTo(caster))
                {
                    continue;
                }

                if ((other.DrawPos.Yto0() - focusPos).sqrMagnitude <= radius * radius)
                {
                    JudgementBirdVfxUtility.SpawnPaleSlash(
                        map,
                        other.DrawPos.Yto0(),
                        yaw + Rand.Range(-45f, 45f),
                        scale * 0.80f,
                        flipSweep: !flipSweep,
                        isGoldenVerdict: isGolden,
                        lifeTicks: 14);
                    other.TakeDamage(new DamageInfo(verdictDef, paleDamage * 0.72f, 1f, instigator: caster, weapon: weaponDef));
                    cleaved++;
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
