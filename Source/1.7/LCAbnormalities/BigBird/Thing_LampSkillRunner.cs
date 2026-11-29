using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.BigBird
{
    /// <summary>驱动「提灯引渡」第 2 拍（第 26 tick）重锤砸地爆裂演出的逻辑实体。</summary>
    public class Thing_LampSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private Vector3 lastAnchorPos;
        private float slamRadius;
        private FloatRange slamDmgRange;
        private float armorPen;
        private ThingDef weaponDef;
        private int ageTicks;
        private bool slamExecuted;
        private bool initialized;

        private const int SlamTriggerTick = 26;
        private const int TotalDurationTicks = 92;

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
            lastAnchorPos = initialAnchor.Yto0();
            slamRadius = Mathf.Max(2.0f, radius);
            slamDmgRange = damageRange;
            armorPen = armorPenetration;
            weaponDef = weapon;
            ageTicks = 0;
            slamExecuted = false;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != LampWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            Pawn target = ResolveTarget();
            if (target != null && target.Spawned)
            {
                lastAnchorPos = target.DrawPos.Yto0();
                float updatedAim = EgoWeaponAnimationUtility.ResolveAimAngle(caster, lastAnchorPos);
                EgoWeaponAnimationManager.UpdateAimAngle(caster, updatedAim);
            }

            if (!slamExecuted && ageTicks >= SlamTriggerTick)
            {
                slamExecuted = true;
                ExecuteSlam();
            }

            if (ageTicks >= TotalDurationTicks)
            {
                Destroy();
            }
        }

        private void ExecuteSlam()
        {
            if (Map == null)
            {
                return;
            }

            IntVec3 anchorCell = lastAnchorPos.ToIntVec3().ClampInsideMap(Map);
            if (!anchorCell.InBounds(Map))
            {
                return;
            }

            if (BigBirdDefOf.LC_Lamp_Hammer != null)
            {
                BigBirdDefOf.LC_Lamp_Hammer.PlayOneShot(new TargetInfo(anchorCell, Map));
            }
            if (BigBirdDefOf.LC_BigBird_Dead1 != null)
            {
                BigBirdDefOf.LC_BigBird_Dead1.PlayOneShot(new TargetInfo(anchorCell, Map));
            }

            BigBirdVfxUtility.SpawnLampImpact(Map, lastAnchorPos, radius: slamRadius + 0.3f, proc: true);
            BigBirdVfxUtility.SpawnBiteBurst(Map, lastAnchorPos, scale: 2.8f, duration: 28, windup: false);

            DamageDef skillDmg = BigBirdDefOf.LC_Lamp_SkillBlack ?? LCAnomalyCore.Defs.DamageDefOf.LC_BlackDamage;
            List<Pawn> candidates = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < candidates.Count; i++)
            {
                Pawn foe = candidates[i];
                if (foe == null || foe == caster || foe.Dead || foe.Destroyed || !foe.Spawned || !foe.HostileTo(caster))
                {
                    continue;
                }

                if ((foe.DrawPos.Yto0() - lastAnchorPos).sqrMagnitude <= slamRadius * slamRadius)
                {
                    bool marked = BigBirdDefOf.LC_LampDazed != null && (foe.health?.hediffSet?.HasHediff(BigBirdDefOf.LC_LampDazed) ?? false);
                    float dmg = slamDmgRange.RandomInRange * (marked ? 1.30f : 1.0f);
                    foe.TakeDamage(new DamageInfo(skillDmg, dmg, armorPen, -1f, caster, weapon: weaponDef));
                    if (!foe.Dead && BigBirdDefOf.LC_LampDazed != null)
                    {
                        LCAbnormalitiesHelper.ApplyOrRefreshHediff(foe, BigBirdDefOf.LC_LampDazed, 1.0f);
                        BigBirdVfxUtility.SpawnLampEyeMark(foe, duration: 75);
                    }
                }
            }
        }

        private Pawn ResolveTarget()
        {
            if (primaryTarget != null && !primaryTarget.Dead && !primaryTarget.Destroyed && primaryTarget.Spawned && primaryTarget.Map == Map)
            {
                return primaryTarget;
            }

            if (Map == null || caster == null)
            {
                return null;
            }

            Pawn best = null;
            float bestDistSq = 6.0f * 6.0f;
            IReadOnlyList<Pawn> pawns = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == null || candidate == caster || candidate.Dead || candidate.Destroyed || !candidate.Spawned || !candidate.HostileTo(caster))
                {
                    continue;
                }

                float dSq = (candidate.Position - caster.Position).LengthHorizontalSquared;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = candidate;
                }
            }

            if (best != null)
            {
                primaryTarget = best;
            }
            return best;
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }
    }
}
