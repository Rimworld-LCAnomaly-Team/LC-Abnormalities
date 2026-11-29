using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FleshIdol
{
    /// <summary>血肉偶像特效生成辅助工具。</summary>
    public static class FleshIdolVfxUtility
    {
        public static void EnsurePrayerAura(Thing hostEntity, Map map, IntVec3 pos)
        {
            if (hostEntity == null || map == null || !pos.IsValid || !pos.InBounds(map) || FleshIdolVfxDefOf.LC_FleshIdolPrayerAuraFX == null)
            {
                return;
            }

            var existing = map.listerThings?.ThingsOfDef(FleshIdolVfxDefOf.LC_FleshIdolPrayerAuraFX);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] is Thing_FleshIdolPrayerAura aura && !aura.Destroyed && aura.HostEntity == hostEntity)
                    {
                        return;
                    }
                }
            }

            Thing_FleshIdolPrayerAura spawned = (Thing_FleshIdolPrayerAura)GenSpawn.Spawn(
                FleshIdolVfxDefOf.LC_FleshIdolPrayerAuraFX, pos, map);
            spawned.Initialize(hostEntity);
        }

        public static void SpawnMiracleWave(Map map, Vector3 pos, float radius = 7.5f, int duration = 50)
        {
            if (map == null || FleshIdolVfxDefOf.LC_FleshIdolMiracleWaveFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            Thing_FleshIdolMiracleWave wave = (Thing_FleshIdolMiracleWave)GenSpawn.Spawn(
                FleshIdolVfxDefOf.LC_FleshIdolMiracleWaveFX, cell, map);
            wave.Initialize(
                pos,
                radius,
                duration,
                new Color(1.0f, 0.86f, 0.44f, 1.0f),
                new Color(1.0f, 0.99f, 0.90f, 1.0f),
                1.42f,
                mode: 0.0f);

            FleckMaker.ThrowDustPuffThick(pos, map, 1.5f, new Color(1.0f, 0.90f, 0.56f));
        }

        public static void SpawnHealMote(Pawn healedPawn)
        {
            if (healedPawn == null || !healedPawn.Spawned || healedPawn.Map == null || FleshIdolVfxDefOf.LC_FleshIdolHealMoteFX == null)
            {
                return;
            }

            Thing_FleshIdolHealMote mote = (Thing_FleshIdolHealMote)GenSpawn.Spawn(
                FleshIdolVfxDefOf.LC_FleshIdolHealMoteFX, healedPawn.Position, healedPawn.Map);
            mote.Initialize(healedPawn);
        }

        public static void SpawnRetributionBurst(Map map, Vector3 pos, bool catastrophic)
        {
            if (map == null || FleshIdolVfxDefOf.LC_FleshIdolMiracleWaveFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            Thing_FleshIdolMiracleWave wave = (Thing_FleshIdolMiracleWave)GenSpawn.Spawn(
                FleshIdolVfxDefOf.LC_FleshIdolMiracleWaveFX, cell, map);
            wave.Initialize(
                pos,
                radius: catastrophic ? 13.0f : 3.2f,
                duration: catastrophic ? 62 : 36,
                color: catastrophic ? new Color(0.95f, 0.10f, 0.14f, 1.0f) : new Color(0.74f, 0.14f, 0.42f, 1.0f),
                core: new Color(1.0f, 0.92f, 0.88f, 1.0f),
                customIntensity: catastrophic ? 1.80f : 1.40f,
                mode: 2.0f);

            FleckMaker.ThrowDustPuffThick(pos, map, catastrophic ? 3.2f : 1.6f, new Color(0.72f, 0.08f, 0.10f));
            FleckMaker.ThrowDustPuffThick(pos, map, catastrophic ? 2.4f : 1.2f, new Color(0.16f, 0.04f, 0.10f));
            FleckMaker.ThrowMicroSparks(pos, map);

            if (Find.CurrentMap == map && Find.CameraDriver != null)
            {
                Find.CameraDriver.shaker.DoShake(catastrophic ? 1.05f : 0.48f);
            }
        }
    }
}
