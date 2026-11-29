using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.FairyFestival
{
    /// <summary>精灵盛宴与振翅武器 VFX 生成辅助工具。</summary>
    public static class FairyFestivalVfxUtility
    {
        public static Thing_FairyCareSwarm SpawnCareSwarm(Pawn host)
        {
            if (host == null || !host.Spawned || host.Map == null || FairyFestivalDefOf.LC_FairyCareSwarmFX == null)
            {
                return null;
            }

            IntVec3 cell = host.Position.ClampInsideMap(host.Map);
            if (!cell.InBounds(host.Map))
            {
                return null;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_FairyCareSwarmFX, cell, host.Map) is Thing_FairyCareSwarm swarm)
            {
                swarm.Initialize(host);
                return swarm;
            }

            return null;
        }

        public static void SpawnBlessingDispatch(Map map, Vector3 fromPos, Vector3 toPos)
        {
            if (map == null || FairyFestivalDefOf.LC_FairyBlessingBurstFX == null)
            {
                return;
            }

            IntVec3 cell = toPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_FairyBlessingBurstFX, cell, map) is Thing_FairyBlessingBurst burst)
            {
                burst.InitializeDispatch(fromPos, toPos, radius: 1.75f, duration: 50);
                FleckMaker.ThrowDustPuffThick(toPos, map, 1.25f, new Color(0.45f, 1.0f, 0.80f));
                FleckMaker.ThrowMicroSparks(toPos, map);
            }
        }

        public static void SpawnHealPulse(Map map, Vector3 pos, float radius = 1.15f)
        {
            if (map == null || FairyFestivalDefOf.LC_FairyBlessingBurstFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_FairyBlessingBurstFX, cell, map) is Thing_FairyBlessingBurst burst)
            {
                burst.InitializePulse(pos, radius, duration: 34);
                FleckMaker.ThrowDustPuffThick(pos, map, 0.72f, new Color(0.42f, 1.0f, 0.78f));
            }
        }

        public static void SpawnDevourExecution(Map map, Vector3 pos)
        {
            if (map == null || FairyFestivalDefOf.LC_FairyDevourExecutionFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_FairyDevourExecutionFX, cell, map) is Thing_FairyDevourExecution fx)
            {
                fx.Initialize(pos);
                FleckMaker.ThrowDustPuffThick(pos, map, 1.85f, new Color(0.80f, 0.08f, 0.12f));
                FleckMaker.ThrowMicroSparks(pos, map);
                if (Find.CurrentMap == map && Find.CameraDriver != null)
                {
                    Find.CameraDriver.shaker.DoShake(0.55f);
                }
            }
        }

        public static void SpawnWingbeatSlash(Map map, Vector3 pos, float yawDeg, float scale = 1.65f, bool flipSweep = false, bool crimsonFeastMode = false, int durationTicks = 16)
        {
            if (map == null || FairyFestivalDefOf.LC_WingbeatSlashFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_WingbeatSlashFX, cell, map) is Thing_WingbeatSlash slash)
            {
                slash.Initialize(pos, yawDeg, scale, flipSweep, crimsonFeastMode, durationTicks);
                Color dustCol = crimsonFeastMode
                    ? new Color(0.88f, 0.12f, 0.16f)
                    : new Color(0.45f, 1.0f, 0.80f);
                FleckMaker.ThrowDustPuffThick(pos, map, crimsonFeastMode ? 0.95f : 0.82f, dustCol);
            }
        }

        public static void SpawnWingbeatLifesteal(Map map, Vector3 fromPos, Pawn healRecipient)
        {
            if (map == null || healRecipient == null || FairyFestivalDefOf.LC_WingbeatLifestealFX == null)
            {
                return;
            }

            IntVec3 cell = fromPos.ToIntVec3().ClampInsideMap(map);
            if (!cell.InBounds(map))
            {
                return;
            }

            if (GenSpawn.Spawn(FairyFestivalDefOf.LC_WingbeatLifestealFX, cell, map) is Thing_WingbeatLifesteal fx)
            {
                fx.Initialize(fromPos, healRecipient);
            }
        }
    }
}
