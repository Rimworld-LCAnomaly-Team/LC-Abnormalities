using System.Collections.Generic;
using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.JudgementBird
{
    /// <summary>审判鸟与正义裁决者 VFX 生成辅助工具。</summary>
    public static class JudgementBirdVfxUtility
    {
        public static Thing_JudgementCastAura SpawnCastAura(Pawn caster, float radius, int castDurationTicks)
        {
            if (caster == null || caster.MapHeld == null || JudgementBirdDefOf.LC_JudgementCastAuraFX == null)
            {
                return null;
            }

            IntVec3 cell = caster.PositionHeld.ClampInsideMap(caster.MapHeld);
            if (!cell.InBounds(caster.MapHeld))
            {
                return null;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JudgementCastAuraFX, cell, caster.MapHeld) is Thing_JudgementCastAura aura)
            {
                aura.Initialize(caster, radius, castDurationTicks);
                return aura;
            }

            return null;
        }

        public static void SpawnPaleWave(Map map, Vector3 center, float radius)
        {
            if (map == null || JudgementBirdDefOf.LC_JudgementPaleWaveFX == null)
            {
                return;
            }

            IntVec3 cell = center.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JudgementPaleWaveFX, cell, map) is Thing_JudgementPaleWave wave)
            {
                wave.Initialize(center, radius);
            }
        }

        public static void SpawnGallows(Map map, Vector3 victimPos)
        {
            SpawnGallowsInternal(map, victimPos, null, null);
        }

        public static void TrySpawnGallowsForVictim(Pawn victim, Map fallbackMap = null, Vector3? fallbackPos = null)
        {
            if (victim == null || victim is LC_JudgementBirdPawn)
            {
                return;
            }

            if (victim.Corpse?.ParentHolder is Thing_JudgementGallows)
            {
                return;
            }

            Corpse corpse = (victim.Corpse != null && !victim.Corpse.Destroyed && victim.Corpse.Spawned && victim.Corpse.Map != null)
                ? victim.Corpse
                : null;
            Map map = corpse?.Map ?? fallbackMap ?? victim.MapHeld;
            if (map == null || JudgementBirdDefOf.LC_JudgementGallowsFX == null)
            {
                return;
            }

            List<Thing> existing = map.listerThings?.ThingsOfDef(JudgementBirdDefOf.LC_JudgementGallowsFX);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] is Thing_JudgementGallows g && !g.Destroyed && g.VictimPawnId == victim.thingIDNumber)
                    {
                        return;
                    }
                }
            }

            Vector3 pos = corpse != null
                ? corpse.DrawPos.Yto0()
                : (fallbackPos ?? (victim.PositionHeld.IsValid ? victim.PositionHeld.ToVector3Shifted().Yto0() : Vector3.zero));
            SpawnGallowsInternal(map, pos, corpse, victim);
        }

        private static void SpawnGallowsInternal(Map map, Vector3 victimPos, Corpse corpse, Pawn victim)
        {
            if (map == null || JudgementBirdDefOf.LC_JudgementGallowsFX == null)
            {
                return;
            }

            IntVec3 cell = victimPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JudgementGallowsFX, cell, map) is Thing_JudgementGallows gallows)
            {
                gallows.Initialize(victimPos, corpse, victim);
                LCAbnormalitiesHelper.PlaySoundAt(JudgementBirdDefOf.LC_JudgementBird_Hang, gallows);
            }
        }

        public static void SpawnBandageWisp(Map map, Vector3 pos, Vector3 velocity, float scale, int lifeTicks)
        {
            if (map == null || JudgementBirdDefOf.LC_JudgementBandageFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JudgementBandageFX, cell, map) is Thing_JudgementBandageWisp wisp)
            {
                wisp.Initialize(pos, velocity, scale, lifeTicks);
            }
        }

        public static void SpawnPaleSlash(Map map, Vector3 pos, float yawAngleDeg, float scale, bool flipSweep, bool isGoldenVerdict = false, int lifeTicks = 16, float spanRad = 2.45f)
        {
            if (map == null || JudgementBirdDefOf.LC_JustitiaSlashFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JustitiaSlashFX, cell, map) is Thing_JustitiaSlash slash)
            {
                slash.Initialize(pos, yawAngleDeg, scale, flipSweep, isGoldenVerdict, lifeTicks, spanRad);
            }
        }

        public static void SpawnJustitiaCombo(Map map, Vector3 targetPos, float attackYawDeg, bool extendedVerdict)
        {
            if (map == null || JudgementBirdDefOf.LC_JustitiaComboFX == null)
            {
                return;
            }

            IntVec3 cell = targetPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(JudgementBirdDefOf.LC_JustitiaComboFX, cell, map) is Thing_JustitiaComboRunner runner)
            {
                runner.Initialize(targetPos, attackYawDeg, extendedVerdict);
            }
        }
    }
}
