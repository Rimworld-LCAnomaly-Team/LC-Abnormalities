using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    /// <summary>驱动「热心伐木斩」第 24 tick 铁闸熔炉断头斩的纯逻辑实体。</summary>
    public class Thing_LoggingSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float cleaveRadius;
        private FloatRange executeDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool executeDone;
        private bool initialized;

        private const int ExecuteTick = 24;
        private const int TotalDurationTicks = 86;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange executeDmg,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            cleaveRadius = Mathf.Max(2.0f, radius);
            executeDmgRange = executeDmg;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            executeDone = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != LoggingWeaponAnimHandler.WeaponDefName)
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

            if (!executeDone && ageTicks >= ExecuteTick)
            {
                executeDone = true;
                ExecuteGuillotineChop();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteGuillotineChop()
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

            WarmHeartedWoodsmanDefOf.LC_Woodsman_AxeHit?.PlayOneShot(new TargetInfo(cell, Map));
            WarmHeartedWoodsmanVfxUtility.SpawnShutterExecution(Map, anchorPos, scale: 2.9f, lifeTicks: 32);
            WarmHeartedWoodsmanVfxUtility.SpawnFurnaceAura(Map, anchorPos, scale: 2.5f, lifeTicks: 28);

            bool anyHit = false;
            DamageDef redDef = LCAnomalyCore.Defs.DamageDefOf.LC_RedDamage;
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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= cleaveRadius * cleaveRadius)
                {
                    anyHit = true;
                    bool lowHp = (foe.health?.summaryHealth?.SummaryHealthPercent ?? 1f) < 0.50f;
                    float dmg = executeDmgRange.RandomInRange * (lowHp ? 1.30f : 1.0f);
                    foe.TakeDamage(new DamageInfo(redDef, dmg, armorPen + 0.1f, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        foe.stances?.stunner?.StunFor(55, caster, addBattleLog: false);
                    }
                }
            }

            if (anyHit)
            {
                LCAbnormalitiesHelper.HealInjuries(caster, 8f);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
