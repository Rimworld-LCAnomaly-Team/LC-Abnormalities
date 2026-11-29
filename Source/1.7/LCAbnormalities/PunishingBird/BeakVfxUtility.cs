using System.Collections.Generic;
using LCAnomalyCore.Render.Weapon;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace LCAbnormalities.PunishingBird
{
    public static class BeakVfxUtility
    {
        public static void SpawnTracer(Map map, Vector3 start, Vector3 end, bool heavy = false)
        {
            if (map == null || PunishingBirdDefOf.LC_BeakTracerFX == null)
            {
                return;
            }

            IntVec3 cell = start.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(PunishingBirdDefOf.LC_BeakTracerFX, cell, map) is Thing_BeakTracer tracer)
            {
                tracer.Initialize(start, end, heavy);
            }
        }

        public static void SpawnPeckBurst(Map map, Vector3 pos, float scale = 1.0f, int lifeTicks = 12)
        {
            SpawnImpact(map, pos, mode: 0f, scale: scale, lifeTicks: lifeTicks);
        }

        public static void SpawnMawSnap(Map map, Vector3 pos, float scale = 2.85f, int lifeTicks = 26)
        {
            SpawnImpact(map, pos, mode: 1f, scale: scale, lifeTicks: lifeTicks);
        }

        private static void SpawnImpact(Map map, Vector3 pos, float mode, float scale, int lifeTicks)
        {
            if (map == null || PunishingBirdDefOf.LC_BeakImpactFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(PunishingBirdDefOf.LC_BeakImpactFX, cell, map) is Thing_BeakImpact impact)
            {
                impact.Initialize(pos, mode, scale, lifeTicks);
            }
        }
    }
}
