using LCAbnormalities.Shared;
using UnityEngine;
using Verse;

namespace LCAbnormalities.WarmHeartedWoodsman
{
    public static class WarmHeartedWoodsmanVfxUtility
    {
        public static void SpawnShutterExecution(Map map, Vector3 pos, float scale = 2.6f, int lifeTicks = 34)
        {
            if (map == null || WarmHeartedWoodsmanDefOf.LC_WoodsmanShutterFX == null) return;
            IntVec3 cell = pos.ToIntVec3();
            if (!cell.InBounds(map)) return;
            if (GenSpawn.Spawn(WarmHeartedWoodsmanDefOf.LC_WoodsmanShutterFX, cell, map) is Thing_WoodsmanShutterFX fx)
            {
                fx.Position = cell;
                fx.Init(scale, lifeTicks);
            }
        }

        public static void SpawnFurnaceAura(Map map, Vector3 pos, float scale = 2.4f, int lifeTicks = 32)
        {
            if (map == null || WarmHeartedWoodsmanDefOf.LC_WoodsmanFurnaceAuraFX == null) return;
            IntVec3 cell = pos.ToIntVec3();
            if (!cell.InBounds(map)) return;
            if (GenSpawn.Spawn(WarmHeartedWoodsmanDefOf.LC_WoodsmanFurnaceAuraFX, cell, map) is Thing_WoodsmanFurnaceAuraFX fx)
            {
                fx.Position = cell;
                fx.Init(scale, lifeTicks);
            }
        }
    }
}
