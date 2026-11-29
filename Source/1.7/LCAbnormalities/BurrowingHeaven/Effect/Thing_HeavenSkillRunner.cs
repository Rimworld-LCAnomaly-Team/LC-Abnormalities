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
    /// <summary>驱动「地棘贯狱」第 2 拍（第 20 tick）破土荆棘爆发的纯逻辑实体。</summary>
    public class Thing_HeavenSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float eruptionRadius;
        private FloatRange spireDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool erupted;
        private bool initialized;

        private const int EruptTriggerTick = 20;
        private const int TotalDurationTicks = 86;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange damageRange,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            eruptionRadius = Mathf.Max(2.0f, radius);
            spireDmgRange = damageRange;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            erupted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != HeavenWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                anchorPos = primaryTarget.DrawPos.Yto0();
                EgoWeaponAnimationManager.UpdateAimAngle(caster, EgoWeaponAnimationUtility.ResolveAimAngle(caster, anchorPos));
            }

            if (!erupted && ageTicks >= EruptTriggerTick)
            {
                erupted = true;
                TriggerEruption();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void TriggerEruption()
        {
            if (Map == null)
            {
                return;
            }

            IntVec3 cell = anchorPos.ToIntVec3().ClampInsideMap(Map);
            if (!cell.InBounds(Map))
            {
                return;
            }

            Def.SoundDefOf.BurrowingHeaven_scream?.PlayOneShot(new TargetInfo(cell, Map));
            HeavenVfxUtility.SpawnRootSpire(Map, anchorPos, 0f, widthScale: 2.35f, heightScale: 3.10f, lifeTicks: 42);
            for (int i = 0; i < 4; i++)
            {
                float ang = i * (Mathf.PI * 0.5f) + 0.4f;
                Vector3 offset = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 1.15f;
                HeavenVfxUtility.SpawnRootSpire(Map, anchorPos + offset, Rand.Range(-10f, 10f), widthScale: 1.55f, heightScale: 2.20f, lifeTicks: 34);
            }

            DamageDef skillDmg = Def.DamageDefOf.LC_Heaven_SkillRed ?? LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
            List<Pawn> candidates = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= eruptionRadius * eruptionRadius)
                {
                    foe.TakeDamage(new DamageInfo(skillDmg, spireDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead)
                    {
                        foe.stances?.stunner?.StunFor(65, caster, addBattleLog: false);
                    }
                }
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
