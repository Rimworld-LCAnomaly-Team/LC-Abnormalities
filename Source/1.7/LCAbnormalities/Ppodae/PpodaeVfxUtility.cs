using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Util;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Ppodae
{
    public static class PpodaeVfxUtility
    {
        public static void SpawnSlamBurst(Map map, Vector3 pos, float scale = 2.4f, int lifeTicks = 24)
        {
            if (map == null || PpodaeDefOf.LC_PpodaeSlamFX == null) return;
            IntVec3 cell = pos.ToIntVec3();
            if (!cell.InBounds(map)) return;
            if (GenSpawn.Spawn(PpodaeDefOf.LC_PpodaeSlamFX, cell, map) is Thing_PpodaeSlamFX fx)
            {
                fx.Position = cell;
                fx.Init(scale, lifeTicks);
            }
        }
    }
}
