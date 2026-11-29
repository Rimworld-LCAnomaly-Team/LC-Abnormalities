using RimWorld;
using UnityEngine;
using Verse;

namespace LCAbnormalities.OldBeliefAndPromise
{
    /// <summary>古老的信念与承诺特效生成工具。</summary>
    public static class OldBeliefVfxUtility
    {
        public static void EnsureOracleAura(Thing hostEntity, Map map, IntVec3 pos)
        {
            if (hostEntity == null || map == null || !pos.IsValid || !pos.InBounds(map) || OldBeliefVfxDefOf.LC_OldBeliefOracleAuraFX == null)
            {
                return;
            }

            var existing = map.listerThings?.ThingsOfDef(OldBeliefVfxDefOf.LC_OldBeliefOracleAuraFX);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] is Thing_OldBeliefOracleAura aura && !aura.Destroyed && aura.HostEntity == hostEntity)
                    {
                        return;
                    }
                }
            }

            Thing_OldBeliefOracleAura spawned = (Thing_OldBeliefOracleAura)GenSpawn.Spawn(
                OldBeliefVfxDefOf.LC_OldBeliefOracleAuraFX, pos, map);
            spawned.Initialize(hostEntity);
        }

        public static void SpawnResultBurst(Map map, Vector3 pos, bool betrayal, float radius = 2.8f, int duration = 44)
        {
            if (map == null || OldBeliefVfxDefOf.LC_OldBeliefResultBurstFX == null)
            {
                return;
            }

            IntVec3 cell = pos.ToIntVec3().ClampInsideMap(map);
            Thing_OldBeliefResultBurst burst = (Thing_OldBeliefResultBurst)GenSpawn.Spawn(
                OldBeliefVfxDefOf.LC_OldBeliefResultBurstFX, cell, map);
            burst.Initialize(pos, betrayal, radius, duration);

            if (betrayal)
            {
                FleckMaker.ThrowDustPuffThick(pos, map, 1.8f, new Color(0.20f, 0.10f, 0.36f));
                FleckMaker.ThrowMicroSparks(pos, map);
                if (Find.CurrentMap == map && Find.CameraDriver != null)
                {
                    Find.CameraDriver.shaker.DoShake(0.48f);
                }
            }
            else
            {
                FleckMaker.ThrowDustPuffThick(pos, map, 1.6f, new Color(1.0f, 0.88f, 0.34f));
                FleckMaker.ThrowMicroSparks(pos, map);
            }
        }

        public static void SpawnOrbTransfer(Map map, Vector3 from, Vector3 to, Pawn trackEndPawn, bool goldenSuccess, bool shatter, int duration = 32)
        {
            if (map == null || OldBeliefVfxDefOf.LC_OldBeliefOrbTransferFX == null)
            {
                return;
            }

            IntVec3 cell = from.ToIntVec3().ClampInsideMap(map);
            Thing_OldBeliefOrbTransfer orb = (Thing_OldBeliefOrbTransfer)GenSpawn.Spawn(
                OldBeliefVfxDefOf.LC_OldBeliefOrbTransferFX, cell, map);
            orb.Initialize(from, to, trackEndPawn, goldenSuccess, shatter, duration);
        }
    }
}
