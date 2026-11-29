using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>驱动「极寒决斗」第 18 tick 三阶冰吻霜裂爆发的纯逻辑实体。</summary>
    public class Thing_FrostSplinterSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 anchorPos;
        private float burstRadius;
        private FloatRange shatterDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool burstExecuted;
        private bool initialized;

        private const int BurstTick = 18;
        private const int TotalDurationTicks = 80;

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            Vector3 initialAnchor,
            float radius,
            FloatRange shatterDmg,
            float armorPenetration,
            ThingDef weapon)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            anchorPos = initialAnchor.Yto0();
            burstRadius = Mathf.Max(2.0f, radius);
            shatterDmgRange = shatterDmg;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            burstExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != FrostSplinterWeaponAnimHandler.WeaponDefName)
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

            if (!burstExecuted && ageTicks >= BurstTick)
            {
                burstExecuted = true;
                ExecuteGlacialShatter();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteGlacialShatter()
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

            SnowQueenDefOf.LC_SnowQueen_EnergyFreeze?.PlayOneShot(new TargetInfo(cell, Map));
            SnowQueenVfxUtility.SpawnKissBurst(Map, anchorPos, isThirdKiss: true);
            SnowQueenVfxUtility.SpawnFrostSplinterHit(Map, anchorPos);

            DamageDef whiteDef = LCAnomalyCore.Defs.DamageDefOf.LC_WhiteDamage;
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

                if ((foe.DrawPos.Yto0() - anchorPos).sqrMagnitude <= burstRadius * burstRadius)
                {
                    foe.TakeDamage(new DamageInfo(whiteDef, shatterDmgRange.RandomInRange, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && !foe.Destroyed)
                    {
                        if (SnowQueenDefOf.LC_FrostSlow != null)
                        {
                            LCAbnormalitiesHelper.ApplyOrRefreshHediff(foe, SnowQueenDefOf.LC_FrostSlow, 1f);
                        }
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
