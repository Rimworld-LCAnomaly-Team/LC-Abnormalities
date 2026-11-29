using LCAbnormalities.Shared;
using LCAnomalyCore.Comp;
using LCAnomalyCore.Misc;
using LCAnomalyCore.Util;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.Schadenfreude
{
    /// <summary>幸灾乐祸与 E.G.O. 武器“凝视”VFX 生成辅助工具。</summary>
    public static class SchadenfreudeVfxUtility
    {
        public static Thing_SchadenfreudeWatchAura SpawnWatchAura(Pawn schadenPawn, bool sawTelegraphMode)
        {
            if (schadenPawn == null || schadenPawn.MapHeld == null || !schadenPawn.PositionHeld.InBounds(schadenPawn.MapHeld) || SchadenfreudeDefOf.LC_SchadenfreudeWatchAuraFX == null)
            {
                return null;
            }

            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_SchadenfreudeWatchAuraFX, schadenPawn.PositionHeld, schadenPawn.MapHeld) is Thing_SchadenfreudeWatchAura fx)
            {
                fx.Initialize(schadenPawn, sawTelegraphMode);
                return fx;
            }

            return null;
        }

        public static Thing_SchadenfreudeKeyholePulse SpawnKeyholePulse(Map map, Vector3 pos, float scale = 3.2f, int lifeTicks = 26, bool withEyeMedallion = true)
        {
            if (map == null || SchadenfreudeDefOf.LC_SchadenfreudeKeyholePulseFX == null)
            {
                return null;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_SchadenfreudeKeyholePulseFX, cell, map) is Thing_SchadenfreudeKeyholePulse fx)
            {
                fx.Initialize(pos, scale, lifeTicks, withEyeMedallion);
                return fx;
            }

            return null;
        }

        public static Thing_SchadenfreudeSawVortex SpawnSawVortex(Pawn schadenPawn)
        {
            if (schadenPawn == null || !schadenPawn.Spawned || schadenPawn.Map == null || SchadenfreudeDefOf.LC_SchadenfreudeSawVortexFX == null)
            {
                return null;
            }

            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_SchadenfreudeSawVortexFX, schadenPawn.Position, schadenPawn.Map) is Thing_SchadenfreudeSawVortex fx)
            {
                fx.Initialize(schadenPawn);
                return fx;
            }

            return null;
        }

        public static Thing_SchadenfreudeDrillThrust SpawnDrillThrust(Map map, Vector3 fromPos, Vector3 toPos, int lifeTicks = 18)
        {
            if (map == null || SchadenfreudeDefOf.LC_SchadenfreudeDrillThrustFX == null)
            {
                return null;
            }

            IntVec3 cell = toPos.ToIntVec3().ClampInsideMap(map);
            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_SchadenfreudeDrillThrustFX, cell, map) is Thing_SchadenfreudeDrillThrust fx)
            {
                fx.Initialize(fromPos, toPos, lifeTicks);
                return fx;
            }

            return null;
        }

        public static Thing_SchadenfreudeBloodBurst SpawnBloodBurst(Map map, Vector3 pos, float yawDeg, float scale = 1.0f, int lifeTicks = 18)
        {
            if (map == null || SchadenfreudeDefOf.LC_SchadenfreudeBloodBurstFX == null)
            {
                return null;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_SchadenfreudeBloodBurstFX, cell, map) is Thing_SchadenfreudeBloodBurst fx)
            {
                fx.Initialize(pos, yawDeg, scale, lifeTicks);
                return fx;
            }

            return null;
        }

        public static Thing_GazeSawSlash SpawnGazeSlash(Map map, Vector3 pos, float yawDeg, float scale = 1.60f, bool flipSweep = false, int lifeTicks = 14, float spanRad = 2.65f)
        {
            if (map == null || SchadenfreudeDefOf.LC_GazeSawSlashFX == null)
            {
                return null;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_GazeSawSlashFX, cell, map) is Thing_GazeSawSlash fx)
            {
                fx.Initialize(pos, yawDeg, scale, flipSweep, lifeTicks, spanRad);
                return fx;
            }

            return null;
        }

        public static Thing_GazeSawFlurryRunner SpawnGazeFlurry(Map map, Vector3 hitPos, float attackYawDeg, bool watchedBoost)
        {
            if (map == null || SchadenfreudeDefOf.LC_GazeFlurryFX == null)
            {
                return null;
            }

            IntVec3 cell = hitPos.ToIntVec3().ClampInsideMap(map);
            if (GenSpawn.Spawn(SchadenfreudeDefOf.LC_GazeFlurryFX, cell, map) is Thing_GazeSawFlurryRunner fx)
            {
                fx.Initialize(hitPos, attackYawDeg, watchedBoost);
                return fx;
            }

            return null;
        }
    }
}
