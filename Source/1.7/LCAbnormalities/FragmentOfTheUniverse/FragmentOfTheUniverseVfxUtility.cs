using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FragmentOfTheUniverse
{
    public static class FragmentOfTheUniverseVfxUtility
    {
        public static void SpawnSongWave(Map map, Vector3 pos, float scale = 6.0f, int lifeTicks = 42)
        {
            if (map == null || FragmentOfTheUniverseDefOf.LC_CosmosSongWaveFX == null) return;
            IntVec3 cell = pos.ToIntVec3();
            if (!cell.InBounds(map)) return;
            if (GenSpawn.Spawn(FragmentOfTheUniverseDefOf.LC_CosmosSongWaveFX, cell, map) is Thing_CosmosSongWaveFX fx)
            {
                fx.Position = cell;
                fx.Init(scale, lifeTicks);
            }
        }
    }
}
