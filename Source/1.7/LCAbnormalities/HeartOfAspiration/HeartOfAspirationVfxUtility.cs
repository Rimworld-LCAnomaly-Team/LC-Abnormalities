using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.HeartOfAspiration
{
    /// <summary>渴望之心特效生成辅助工具。</summary>
    public static class HeartOfAspirationVfxUtility
    {
        public static void EnsureBearerAura(Pawn bearer, Thing toolEntity)
        {
            if (bearer == null || !bearer.Spawned || bearer.Map == null || toolEntity == null || HeartOfAspirationVfxDefOf.LC_HeartBearerAuraFX == null)
            {
                return;
            }

            var existing = bearer.Map.listerThings?.ThingsOfDef(HeartOfAspirationVfxDefOf.LC_HeartBearerAuraFX);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] is Thing_HeartBearerAura aura && !aura.Destroyed && aura.Bearer == bearer)
                    {
                        return;
                    }
                }
            }

            Thing_HeartBearerAura spawned = (Thing_HeartBearerAura)GenSpawn.Spawn(
                HeartOfAspirationVfxDefOf.LC_HeartBearerAuraFX, bearer.Position, bearer.Map);
            spawned.Initialize(bearer, toolEntity);
        }

        public static void SpawnPulseWave(Map map, Vector3 pos, float radius = 1.6f, int duration = 26, bool satisfied = false, bool restless = false)
        {
            if (map == null || HeartOfAspirationVfxDefOf.LC_HeartPulseWaveFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            Thing_HeartPulseWave wave = (Thing_HeartPulseWave)GenSpawn.Spawn(
                HeartOfAspirationVfxDefOf.LC_HeartPulseWaveFX, cell, map);
            Color col = satisfied
                ? new Color(1.0f, 0.48f, 0.22f, 1.0f)
                : (restless ? new Color(1.0f, 0.14f, 0.48f, 1.0f) : new Color(0.96f, 0.16f, 0.26f, 1.0f));
            Color core = satisfied
                ? new Color(1.0f, 0.94f, 0.72f, 1.0f)
                : new Color(1.0f, 0.84f, 0.86f, 1.0f);

            wave.Initialize(pos, radius, duration, col, core, restless ? 1.48f : 1.28f, mode: 1.0f);
        }

        public static void SpawnFrenzyBurst(Map map, Vector3 pos)
        {
            if (map == null || HeartOfAspirationVfxDefOf.LC_HeartPulseWaveFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            Thing_HeartPulseWave wave = (Thing_HeartPulseWave)GenSpawn.Spawn(
                HeartOfAspirationVfxDefOf.LC_HeartPulseWaveFX, cell, map);
            wave.Initialize(
                pos,
                radius: 3.8f,
                duration: 40,
                color: new Color(0.98f, 0.10f, 0.28f, 1.0f),
                core: new Color(1.0f, 0.92f, 0.94f, 1.0f),
                customIntensity: 1.72f,
                mode: 2.0f);

            FleckMaker.ThrowDustPuffThick(pos, map, 2.0f, new Color(0.88f, 0.10f, 0.20f));
            FleckMaker.ThrowDustPuffThick(pos, map, 1.35f, new Color(0.95f, 0.82f, 0.86f));
            FleckMaker.ThrowMicroSparks(pos, map);

            if (Find.CurrentMap == map && Find.CameraDriver != null)
            {
                Find.CameraDriver.shaker.DoShake(0.60f);
            }
        }
    }
}
