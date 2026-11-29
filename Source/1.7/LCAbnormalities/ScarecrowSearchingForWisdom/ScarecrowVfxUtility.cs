using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.ScarecrowSearchingForWisdom
{
    public static class ScarecrowVfxUtility
    {
        public static void SpawnDrainAura(Map map, Vector3 pos, float scale = 2.6f, int lifeTicks = 210)
        {
            if (map == null || ScarecrowDefOf.LC_ScarecrowDrainBeamFX == null) return;
            IntVec3 cell = pos.ToIntVec3();
            if (!cell.InBounds(map)) return;
            if (GenSpawn.Spawn(ScarecrowDefOf.LC_ScarecrowDrainBeamFX, cell, map) is Thing_ScarecrowDrainBeamFX fx)
            {
                fx.Position = cell;
                fx.Init(scale, lifeTicks);
            }
        }
    }
}
