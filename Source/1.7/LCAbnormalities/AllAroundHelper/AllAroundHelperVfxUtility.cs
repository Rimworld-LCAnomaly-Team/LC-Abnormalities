using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.AllAroundHelper
{
    /// <summary>小帮手与粉碎机 Mk4 VFX 生成辅助工具。</summary>
    public static class AllAroundHelperVfxUtility
    {
        public static Thing_HelperChargeTelegraph SpawnChargeTelegraph(Pawn helper, IntVec3 targetCell)
        {
            if (helper == null || !helper.Spawned || helper.Map == null || AllAroundHelperDefOf.LC_HelperChargeTelegraphFX == null)
            {
                return null;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_HelperChargeTelegraphFX, helper.Position, helper.Map) is Thing_HelperChargeTelegraph fx)
            {
                fx.Initialize(helper, targetCell);
                return fx;
            }

            return null;
        }

        public static Thing_HelperSawVortex SpawnSawVortex(Pawn helper)
        {
            if (helper == null || !helper.Spawned || helper.Map == null || AllAroundHelperDefOf.LC_HelperSawVortexFX == null)
            {
                return null;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_HelperSawVortexFX, helper.Position, helper.Map) is Thing_HelperSawVortex fx)
            {
                fx.Initialize(helper);
                return fx;
            }

            return null;
        }

        public static void SpawnDashTrail(Map map, Vector3 fromPos, Vector3 toPos, float width = 1.85f, int lifeTicks = 24)
        {
            if (map == null || AllAroundHelperDefOf.LC_HelperDashTrailFX == null)
            {
                return;
            }

            IntVec3 anchor = ((fromPos + toPos) * 0.5f).ToIntVec3().ClampInsideMap(map);
            if (!anchor.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_HelperDashTrailFX, anchor, map) is Thing_HelperDashTrail fx)
            {
                fx.Initialize(fromPos, toPos, width, lifeTicks);
            }
        }

        public static void SpawnSawSlash(Map map, Vector3 pos, float yawAngleDeg, float scale = 1.65f, bool flipSweep = false, int lifeTicks = 14, float spanRad = 2.65f)
        {
            if (map == null || AllAroundHelperDefOf.LC_GrinderSawSlashFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            if (!anchor.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_GrinderSawSlashFX, anchor, map) is Thing_GrinderSawSlash fx)
            {
                fx.Initialize(pos, yawAngleDeg, scale, flipSweep, lifeTicks, spanRad);
            }
        }

        public static void SpawnGrinderFlurry(Map map, Vector3 hitPos, float attackYawDeg)
        {
            if (map == null || AllAroundHelperDefOf.LC_GrinderFlurryFX == null)
            {
                return;
            }

            IntVec3 anchor = hitPos.ToIntVec3().ClampInsideMap(map);
            if (!anchor.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_GrinderFlurryFX, anchor, map) is Thing_GrinderMk4FlurryRunner fx)
            {
                fx.Initialize(hitPos, attackYawDeg);
            }
        }

        public static void SpawnSparkBurst(Map map, Vector3 pos, float scale = 0.75f, int lifeTicks = 14, bool isCrimson = false)
        {
            if (map == null || AllAroundHelperDefOf.LC_HelperSparkBurstFX == null)
            {
                return;
            }

            IntVec3 anchor = pos.ToIntVec3().ClampInsideMap(map);
            if (!anchor.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(AllAroundHelperDefOf.LC_HelperSparkBurstFX, anchor, map) is Thing_HelperSparkBurst fx)
            {
                fx.Initialize(pos, scale, lifeTicks, isCrimson);
            }
        }
    }
}
