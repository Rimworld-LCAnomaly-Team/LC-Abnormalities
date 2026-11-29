using System;
using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.LittleRedRidingHoodedMercenary
{
    /// <summary>驱动赤红疤痕「猩红狩猎连射」后续节拍（交叉重劈/贴脸双枪/中距连射+回旋飞镰）的演出实体。</summary>
    public class Thing_CrimsonScarSkillRunner : Thing
    {
        private Pawn caster;
        private Pawn primaryTarget;
        private bool isCloseRange;
        private FloatRange sickleRange;
        private FloatRange shotRange;
        private float armorPen;
        private float bonusMult;
        private bool berserk;
        private int ageTicks;
        private int totalTicks;
        private int nextBeatIndex;
        private bool initialized;

        private static readonly int[] CloseBeats = { 54, 86, 106 };
        private static readonly int[] RangedBeats = { 26, 74 };

        public void Initialize(
            Pawn casterPawn,
            Pawn targetPawn,
            bool closeCombo,
            FloatRange sickleDmg,
            FloatRange shotDmg,
            float armorPenetration,
            float damageMultiplier,
            bool isBerserk)
        {
            caster = casterPawn;
            primaryTarget = targetPawn;
            isCloseRange = closeCombo;
            sickleRange = sickleDmg;
            shotRange = shotDmg;
            armorPen = armorPenetration;
            bonusMult = damageMultiplier;
            berserk = isBerserk;
            ageTicks = 0;
            totalTicks = closeCombo ? 124 : 106;
            nextBeatIndex = 0;
            initialized = true;
        }

        protected override void Tick()
        {
            if (!initialized || caster == null || caster.Dead || caster.Destroyed || !caster.Spawned || Map == null)
            {
                Destroy();
                return;
            }

            if (caster.equipment?.Primary?.def?.defName != CrimsonScarWeaponAnimHandler.WeaponDefName)
            {
                Destroy();
                return;
            }

            ageTicks++;

            Pawn beatTarget = ResolveBeatTarget();
            if (beatTarget != null && beatTarget.Spawned)
            {
                float updatedAim = EgoWeaponAnimationUtility.ResolveAimAngle(caster, beatTarget.DrawPos);
                EgoWeaponAnimationManager.UpdateAimAngle(caster, updatedAim);
            }

            int[] schedule = isCloseRange ? CloseBeats : RangedBeats;
            while (nextBeatIndex < schedule.Length && ageTicks >= schedule[nextBeatIndex])
            {
                int idx = nextBeatIndex++;
                if (beatTarget == null || beatTarget.Dead || beatTarget.Destroyed || !beatTarget.Spawned)
                {
                    continue;
                }

                if (isCloseRange)
                {
                    if (idx == 0)
                    {
                        CompAbilityEffect_CrimsonScarBarrage.ExecuteSickleBeat(
                            caster,
                            beatTarget,
                            sickleRange.RandomInRange * bonusMult * 1.10f,
                            armorPen,
                            berserk,
                            flipSweep: true);
                    }
                    else
                    {
                        CompAbilityEffect_CrimsonScarBarrage.ExecuteShotgunBeat(
                            caster,
                            beatTarget,
                            shotRange.RandomInRange * bonusMult * (idx == 2 ? 1.15f : 1.0f),
                            armorPen,
                            berserk);
                    }
                }
                else
                {
                    if (idx == 0)
                    {
                        CompAbilityEffect_CrimsonScarBarrage.ExecuteShotgunBeat(
                            caster,
                            beatTarget,
                            shotRange.RandomInRange * bonusMult * 1.10f,
                            armorPen,
                            berserk);
                    }
                    else
                    {
                        LCAbnormalitiesHelper.PlaySoundAt(LittleRedDefOf.LC_LittleRed_Throw, caster);
                        Vector3 start = caster.DrawPos.Yto0();
                        Vector3 dest = beatTarget.DrawPos.Yto0();
                        LittleRedVfxUtility.SpawnThrownSickle(
                            Map,
                            caster,
                            start,
                            dest,
                            sickleRange.RandomInRange * bonusMult,
                            isHired: true);
                    }
                }
            }

            if (ageTicks >= totalTicks)
            {
                Destroy();
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
        }

        private Pawn ResolveBeatTarget()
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
            float bestDistSq = 12.5f * 12.5f;
            IReadOnlyList<Pawn> pawns = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == null || candidate == caster || candidate.Dead || candidate.Destroyed || !candidate.Spawned)
                {
                    continue;
                }

                if (!candidate.HostileTo(caster))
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
    }
}
