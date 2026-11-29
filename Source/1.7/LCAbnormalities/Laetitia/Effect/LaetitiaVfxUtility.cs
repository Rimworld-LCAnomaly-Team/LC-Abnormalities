using System.Collections.Generic;
using Laetitia.Comp;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Laetitia.Effect
{
    public static class LaetitiaVfxUtility
    {
        public static void SpawnHeartBloom(Map map, Vector3 pos, float scale = 1.0f, int lifeTicks = 16)
        {
            SpawnHeartBurstInternal(map, pos, mode: 0f, scale: scale, lifeTicks: lifeTicks);
        }

        public static void SpawnHeartbreakBurst(Map map, Vector3 pos, float scale = 4.2f, int lifeTicks = 34)
        {
            SpawnHeartBurstInternal(map, pos, mode: 1f, scale: scale, lifeTicks: lifeTicks);
        }

        private static void SpawnHeartBurstInternal(Map map, Vector3 pos, float mode, float scale, int lifeTicks)
        {
            if (map == null || Laetitia.Def.ThingDefOf.LC_LaetitiaHeartBurstFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Laetitia.Def.ThingDefOf.LC_LaetitiaHeartBurstFX, cell, map) is Thing_LaetitiaHeartBurst burst)
            {
                burst.Initialize(pos, mode, scale, lifeTicks);
            }
        }

        public static void SpawnRibbonTracer(Map map, Vector3 start, Vector3 end, bool empowered = false)
        {
            if (map == null || Laetitia.Def.ThingDefOf.LC_LaetitiaRibbonTracerFX == null)
            {
                return;
            }

            IntVec3 cell = start.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(Laetitia.Def.ThingDefOf.LC_LaetitiaRibbonTracerFX, cell, map) is Thing_LaetitiaRibbonTracer tracer)
            {
                tracer.Initialize(start, end, empowered);
            }
        }
    }
}
