using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.SnowQueen
{
    /// <summary>
    /// 冰雪女皇视觉特效生成与防重工具类。
    /// </summary>
    internal static class SnowQueenVfxUtility
    {
        public static void EnsureFrozenPrison(Pawn queen)
        {
            if (queen == null || queen.Dead || queen.Destroyed)
            {
                return;
            }

            Map map = queen.MapHeld;
            IntVec3 cell = queen.PositionHeld;
            if (map == null || !cell.InBounds(map) || SnowQueenVfxDefOf.LC_SnowQueenFrozenPrisonFX == null)
            {
                return;
            }

            List<Thing> existing = map.listerThings.ThingsOfDef(SnowQueenVfxDefOf.LC_SnowQueenFrozenPrisonFX);
            for (int i = 0; i < existing.Count; i++)
            {
                if (existing[i] is Thing_SnowQueenFrozenPrison prison && prison.QueenPawn == queen && !prison.Destroyed)
                {
                    return;
                }
            }

            if (GenSpawn.Spawn(SnowQueenVfxDefOf.LC_SnowQueenFrozenPrisonFX, cell, map) is Thing_SnowQueenFrozenPrison created)
            {
                created.Attach(queen);
            }
        }

        public static void EnsureFirstKissMark(Pawn target)
        {
            if (target == null || target.Dead || !target.Spawned || target.Map == null)
            {
                return;
            }

            if (SnowQueenVfxDefOf.LC_SnowQueenFirstKissMarkFX == null)
            {
                return;
            }

            Map map = target.Map;
            List<Thing> existing = map.listerThings.ThingsOfDef(SnowQueenVfxDefOf.LC_SnowQueenFirstKissMarkFX);
            for (int i = 0; i < existing.Count; i++)
            {
                if (existing[i] is Thing_SnowQueenFirstKissMark mark && mark.HostPawn == target && !mark.Destroyed)
                {
                    return;
                }
            }

            if (target.Position.InBounds(map)
                && GenSpawn.Spawn(SnowQueenVfxDefOf.LC_SnowQueenFirstKissMarkFX, target.Position, map) is Thing_SnowQueenFirstKissMark created)
            {
                created.Attach(target);
            }
        }

        public static void SpawnKissBurst(Map map, Vector3 pos, bool isThirdKiss)
        {
            if (isThirdKiss)
            {
                SpawnBurst(
                    map,
                    pos,
                    radius: 3.1f,
                    mode: 3f,
                    primary: new Color(0.50f, 0.92f, 1.0f, 1.0f),
                    core: new Color(0.95f, 0.99f, 1.0f, 1.0f),
                    lifetime: 44,
                    withShatters: true);
            }
            else
            {
                SpawnBurst(
                    map,
                    pos,
                    radius: 2.1f,
                    mode: 1f,
                    primary: new Color(0.45f, 0.90f, 1.0f, 0.95f),
                    core: new Color(0.90f, 0.98f, 1.0f, 1.0f),
                    lifetime: 32,
                    withShatters: true);
            }
        }

        public static void SpawnDuelWinThaw(Map map, Vector3 pos)
        {
            SpawnBurst(
                map,
                pos,
                radius: 3.3f,
                mode: 2f,
                primary: new Color(0.96f, 0.42f, 0.56f, 1.0f),
                core: new Color(1.0f, 0.90f, 0.72f, 1.0f),
                lifetime: 52,
                withShatters: false);
        }

        public static void SpawnFrostSplinterHit(Map map, Vector3 pos)
        {
            SpawnBurst(
                map,
                pos,
                radius: 1.55f,
                mode: 1f,
                primary: new Color(0.42f, 0.88f, 1.0f, 0.90f),
                core: new Color(0.92f, 0.99f, 1.0f, 1.0f),
                lifetime: 24,
                withShatters: true);
        }

        public static void SpawnIceDeath(Map map, Vector3 pos)
        {
            if (map == null || SnowQueenVfxDefOf.LC_SnowQueenIceDeathFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(SnowQueenVfxDefOf.LC_SnowQueenIceDeathFX, cell, map) is Thing_SnowQueenIceDeath fx)
            {
                fx.Configure(pos);
            }
        }

        private static void SpawnBurst(Map map, Vector3 pos, float radius, float mode, Color primary, Color core, int lifetime, bool withShatters)
        {
            if (map == null || SnowQueenVfxDefOf.LC_SnowQueenFrostBurstFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(SnowQueenVfxDefOf.LC_SnowQueenFrostBurstFX, cell, map) is Thing_SnowQueenFrostBurst fx)
            {
                fx.Configure(pos, radius, mode, primary, core, lifetime, withShatters);
            }
        }
    }
}
